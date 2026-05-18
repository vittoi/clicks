using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ActionQueue
{
    private Queue<Process> processQueue = new Queue<Process>();
    private Process currentProcess;
    private bool isPlayer = false;
    private bool _isInterrupted = false;

    public void Interrupt()
    {
        _isInterrupted = true;
    }

    public bool IsInterrupted()
    {
        return _isInterrupted;
    }

    public void ResetInterruption()
    {
        _isInterrupted = false;
    }

    public ActionQueue(bool isPlayer)
    {
        this.isPlayer = isPlayer;
    }
    public void EnqueueProcess(Process process)
    {
        var lastProcess = processQueue.Count >0 ?  processQueue.Last() : null;
        if (lastProcess != null && lastProcess.stoppable)
        {
            CancelProcess(lastProcess.id);
        }

        Debug.Log($"Processo {process.id} adicionado a fila");
        processQueue.Enqueue(process);

        if(isPlayer)
            UIManager.Instance.InsertQueueUI();

        if (currentProcess == null)
        {
            ExecuteNextProcess();
        }
        else if(currentProcess.stoppable) {
            CancelProcess(currentProcess.id);
            ExecuteNextProcess();

        }
    }

    public void CancelProcess(string processID)
    {
        if (currentProcess != null && currentProcess.id == processID)
        {
            currentProcess.Cancel();
            currentProcess = null;
            ExecuteNextProcess();
        }
        else
        {
            var queueList = processQueue.Select((process, index) => new { process, index }).ToList();
            var processToRemove = queueList.FirstOrDefault(x => x.process.id == processID);

            if (processToRemove != null)
            {
                //Cancela
                processToRemove.process.Cancel();
                //Remove da fila
                processQueue = new Queue<Process>(processQueue.Where(p => p.id != processID));
                //TODO Remove da UI
                UIManager.Instance.DeleteQueueUI(processToRemove.index);
            }
        }
    }

    public void ExecuteNextProcess()
    {
        if (processQueue.Count > 0)
        {
            currentProcess = processQueue.Dequeue();
            if (isPlayer) { 
                UIManager.Instance.DeleteQueueUI();
            }

            Debug.Log($"Executando Processo: {currentProcess.id}");
            currentProcess.ExecuteNextSubAction();
        }
    }

    public void SubActionCompleted()
    {        
        if (!currentProcess.ExecuteNextSubAction())
        {
            currentProcess = null;
            ExecuteNextProcess();
        }
    }

    public Queue<Process> getQueue() {
        return processQueue;
    }
}
