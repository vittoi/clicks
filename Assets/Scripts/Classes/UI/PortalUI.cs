using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PortalUI : MonoBehaviour
{
    [SerializeField] private Button newArea;
    [SerializeField] private Button returnCity;
    public void Setup() {
        newArea.onClick.AddListener(unlockArea);
        returnCity.onClick.AddListener(returnToCity);
    }

    private void returnToCity() {
        CityManager.Instance.onCity = true;
        ExpeditionManager.Instance.endExpedition();
        GameManager.Instance.returnPlayerToInit();
        EventManager.TriggerToogleCam();
        UIManager.Instance.HidePortalOptionsUI();
        EventManager.TriggerToogleCam();
    }
    private void unlockArea()
    {
        Debug.Log("Nao Implementado Ainda");
        UIManager.Instance.HidePortalOptionsUI();
    }
}
