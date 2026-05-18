using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class EventManager
{
    public static event Action<Vector3> OnHandleMoviment;

    public static event Action<Portal> OnPortal;
    public static event Action OnToggleCamera;
    public static event Action<float> OnCameraZoom;
    public static event Action<Vector3, bool, Action> OnMoveToClick;
    public static event Action<ResourceType, Vector3> OnGatherResource;
    public static event Action<ToolData, GameObject> OnToolSelected;
    public static event Action OnJump;
    public static event Action OnDash;
    public static event Action OnRun;


    public static event Action OnConstructionConcluded;
    public static event Action<ResourceType> OnUpdateResourcesUI;
    public static void TriggerMoveToClick(Vector3 destination, bool stoppable, Action arrival = null) {
        OnMoveToClick?.Invoke(destination, stoppable, arrival);
    }
    public static void TriggerToogleCam()
    {
        OnToggleCamera?.Invoke();
    }

    public static void TriggerCameraZoom(float scrollInput) {
        OnCameraZoom?.Invoke(scrollInput);
    }

    public static void TriggerToolSelected(ToolData tool, GameObject toolBase)
    {
        OnToolSelected?.Invoke(tool, toolBase);
    }

    public static void TriggerGatherResouce(ResourceType resource,Vector3 position)
    {
        OnGatherResource?.Invoke(resource, position);
    }

    public static void TriggerConstructionConcluded() { 
        OnConstructionConcluded?.Invoke();
    }

    public static void TriggerPortal(Portal portal)
    {
        OnPortal?.Invoke(portal);
    }

    public static void TriggerUpdateResourcesUI(ResourceType type)
    {
        OnUpdateResourcesUI?.Invoke(type);
    }

    public static void TriggerCameraMoviment(Vector3 direction) { 
        OnHandleMoviment?.Invoke(direction);
    }
    public static void TriggerJump()
    {
        OnJump?.Invoke();
    }
    public static void TriggerDash()
    {
        OnDash?.Invoke();
    }
    public static void TriggerRun()
    {
        OnRun?.Invoke();
    }
}
