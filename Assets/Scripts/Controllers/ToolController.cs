using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ToolController : MonoBehaviour, IClickable
{
    [SerializeField] private ToolData tool;
    [SerializeField] private GameObject stopPoint;
    public bool ConsumeClick => true;

    public void OnClick()
    {
        if (!GameManager.Instance.isPaused() && (!CityManager.Instance.onCity || BuildingManager.Instance.isGateOpen()))
        {
            EventManager.TriggerToolSelected(tool, this.gameObject);
        }
    }


    void OnMouseEnter()
    {
        GetComponent<Renderer>().material.SetFloat("_OutlineWidth", 1.0f);
    }

    public ResourceType getType() {
        return tool.resourceType;
    }

    public Vector3 getStoragePointPosition()
    {
        return stopPoint.transform.position;
    }
}