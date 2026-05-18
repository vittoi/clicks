using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Process
{
    public string id;
    public string name = string.Empty;
    public string description = string.Empty;
    public bool stoppable = false;
    private Queue<Action> _subActions = new Queue<Action>();
    private Action _onProcessComplete;
     

    public Process(string id, Action onComplete = null, bool stoppable = false)
    {
        this.id = id;
        _onProcessComplete = onComplete;
        this.stoppable = stoppable;
    }


    public void AddSubAction(Action action)
    {
        _subActions.Enqueue(action);
    }

    public bool ExecuteNextSubAction()//true para next executada, false para processo terminado
    {
        if (_subActions.Count > 0)
        {
            Action nextAction = _subActions.Dequeue();
            nextAction?.Invoke();
            return true;
        }
        else
        {
            _onProcessComplete?.Invoke();
            return false;
        }
    }

    public void Cancel()
    {
        _subActions.Clear();
        _onProcessComplete?.Invoke();
        Debug.Log($"Processo cancelado: {id}");
    }

    public Queue<Action> getSubActions() { 
        return _subActions;
    }
}
