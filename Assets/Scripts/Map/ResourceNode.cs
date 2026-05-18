using System;
using UnityEngine;

public class ResourceNode : MonoBehaviour
{
    public ResourceType resourceType;
    public int maxResources = 5;
    private int currentResources;
    private bool isTarget = false;

    private ResourceArea resourceArea;

    void Start()
    {
        currentResources = maxResources;
    }

    public void setResourceArea(ResourceArea area)
    {
        resourceArea = area;
    }

    public int gatherResources(int amount)
    {
        int gathered = Mathf.Min(amount, currentResources);
        currentResources -= gathered;

        if (currentResources <= 0)
        {
            resourceArea.RemoveResource(this);
        }

        return gathered;
    }

    public int getCurrentResources()
    {
        return currentResources;
    }

    public bool isTargetForSomeone()
    {
        return isTarget;
    }
    public void setTargetForSomeone( bool isTarget)
    {
        this.isTarget = isTarget;
    }
}
