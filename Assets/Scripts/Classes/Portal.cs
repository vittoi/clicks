using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Portal : MonoBehaviour, IClickable
{
    public bool ConsumeClick => true;

    public void OnClick()
    {
        if (ExpeditionManager.Instance.getOnExpedition() && !GameManager.Instance.isPaused())
        {
            EventManager.TriggerPortal(this);
        }
    }
}
