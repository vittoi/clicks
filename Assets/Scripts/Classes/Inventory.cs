using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Inventory
{
    public string id;
    public Dictionary<ResourceType, RuntimeResourceData> runtimeResources = new Dictionary<ResourceType, RuntimeResourceData>();
    
    public void AddData(RuntimeResourceData data, ResourceType type)
    {
        if (id == "global" || id == "player" || id == "city")
        {
            runtimeResources[type] = data;
        }
        else {
            Debug.Log("Funcao apenas para o invetário Global");
        }
    }

    public Inventory(string id)
    {
        this.id = id;
    }
    public Inventory(string id, ResourceType type, int initialCapacity)
    {
        
        this.id = id;
        runtimeResources.Add(type, new RuntimeResourceData(null, 0, initialCapacity));
    }

    public bool AddResource(ResourceType type, int amount)
    {
        if (!runtimeResources.ContainsKey(type))
        {
            Debug.LogError($"Resource {type} não encontrado no dicionário de runtime");
            return false;
        }

        RuntimeResourceData resource = runtimeResources[type];
        resource.amount = Mathf.Min(resource.amount + amount, resource.maxCapacity);

        EventManager.TriggerUpdateResourcesUI(type);
        return true;
    }

    public int GetResourceAmount(ResourceType type) =>
        runtimeResources.ContainsKey(type) ? runtimeResources[type].amount : 0;

    public int GetMaxCapacity(ResourceType type) =>
        runtimeResources.ContainsKey(type) ? runtimeResources[type].maxCapacity : 0;

    public void IncreaseMaxCapacity(ResourceType type, int increaseAmount)
    {
        if (!runtimeResources.ContainsKey(type)) return;

        runtimeResources[type].maxCapacity += increaseAmount;
    }

    public bool HasSpaceFor(ResourceType type)
    {

        RuntimeResourceData resource = runtimeResources[type];
        return resource.amount < resource.maxCapacity;
    }

    public int GetRemainingCapacity(ResourceType type)
    {
        RuntimeResourceData resource = runtimeResources[type];
        return resource.maxCapacity - resource.amount;
    }

    public void reset()
    {
        foreach (ResourceType type in Enum.GetValues(typeof(ResourceType)))
        {
            if (runtimeResources.ContainsKey(type))
            {
                runtimeResources[type].amount = 0;
            }
        }
    }
    
    public void resetCapacity()
    {
        foreach (ResourceType type in Enum.GetValues(typeof(ResourceType)))
        {
            if (runtimeResources.ContainsKey(type))
            {
                runtimeResources[type].maxCapacity = 0;
            }
        }
    }

    public void setMaxCapacity(ResourceType type, int amount) {
        runtimeResources[type].maxCapacity = amount;
    }
}
