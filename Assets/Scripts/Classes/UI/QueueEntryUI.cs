using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class QueueEntryUI : MonoBehaviour
{

    [SerializeField] private TMP_Text mainText;
    [SerializeField] private Button UnqueueButton;
    [SerializeField] private Image _icon;
    private Process process;
    public void Setup(Process actionProcess)
    {
        process = actionProcess;
        mainText.text = actionProcess.id;
        UnqueueButton.onClick.AddListener(cancelProcess);
    }

    private void cancelProcess() {
        ActionQueueManager.Instance.cancelPlayerProcess(process.id);
        UIManager.Instance.InsertQueueUI();
    }

}
