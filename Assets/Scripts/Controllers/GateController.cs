using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GateController : MonoBehaviour, IClickable
{
    public bool ConsumeClick => true;

    public void OnClick()
    {
        if (CityManager.Instance.onCity)
        {
            UIManager.Instance.showWarning("Deseja começar uma expedição?", OnConfirmExpedition, null);
            
        }
    }

    private void OnConfirmExpedition() {

        GameManager.Instance.ToggleSystemPause(true);

        BuildingManager.Instance.OpenCityGate();
        EventManager.TriggerMoveToClick(new Vector3(0,0,0), false, 
            () => {
                GameManager.Instance.ToggleSystemPause(true);
            });
    }
}
