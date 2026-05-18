using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class QueueUI : MonoBehaviour
{
    [Header("UI Refs")]
    public RectTransform contentPanel;
    public GameObject QueueEntryPrefab;

    public void InsertEntry(Queue<Process> fila)
    {
        if (fila.Count <= 5)
        {
            int lengthQueue = fila.Count;
            Process actionProcess = fila.ToArray()[lengthQueue - 1];

            GameObject newEntrie = Instantiate(QueueEntryPrefab, contentPanel);
            newEntrie.transform.SetAsFirstSibling();
            newEntrie.GetComponent<QueueEntryUI>().Setup(actionProcess);
        }
        
    }

    public void DeleteEntryUI(Queue<Process> fila, int index)
    {
        int lengthQueue = fila.Count;
        if (contentPanel.childCount > 0)
        {
            Destroy(contentPanel.GetChild(contentPanel.childCount - 1 - index).gameObject);
        }
        
        if (lengthQueue >= 5)
        {
            GameObject newEntrie = Instantiate(QueueEntryPrefab, contentPanel);
            Process actionProcess = fila.ToArray()[4];
            newEntrie.transform.SetAsFirstSibling();
            newEntrie.GetComponent<QueueEntryUI>().Setup(actionProcess);
        }
        
    }

}
