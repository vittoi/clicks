using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class RuntimeResourceData
{
    public ResourceData resource;
    public int amount;
    public int maxCapacity;

    public RuntimeResourceData(ResourceData resource, int amount, int maxCapacity)
    {
        this.resource = resource;
        this.amount = amount;
        this.maxCapacity = maxCapacity;
    }
}
