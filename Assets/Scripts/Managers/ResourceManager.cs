using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ResourceManager : MonoBehaviour
{
    public static ResourceManager Instance;
    private ResourceDatabaseSO _resourceDatabase;

    private Inventory globalInventory;
    private Inventory playerInv;
    private Inventory cityInv;
    public int initResources;
    private List<Inventory> NPCInventories;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(this.gameObject);
    }

    void Start()
    {
        _resourceDatabase = DatabaseLoader.DB.resourcesDB;
        InitializeRuntimeResources();        
    }

    private void InitializeRuntimeResources()
    {
        globalInventory = new Inventory("global");
        playerInv = new Inventory("player");
        cityInv = new Inventory("city");

        foreach (ResourceData baseData in _resourceDatabase.resources)
        {
            cityInv.AddData(
            new RuntimeResourceData(baseData, initResources, baseData.baseMaxCapacity),
            baseData.type
        );

            globalInventory.AddData(
                new RuntimeResourceData(baseData, 0, baseData.baseMaxCapacity),
                baseData.type
            );

            playerInv.AddData(
                new RuntimeResourceData(baseData, 0, baseData.baseMaxCapacity),
                baseData.type
            );


        }
        UIManager.Instance.InitializeResources();
        NPCInventories = new List<Inventory>();
        GameManager.Instance.setPlayerInv(playerInv);
        
    }

    public void registerInventory(Inventory inv) { 
        NPCInventories.Add(inv);
    }
    public void unregisterInventory(Inventory inv)
    {
        int index = NPCInventories.FindIndex(npc => npc.id == inv.id);
        if (index != -1)
        {
            NPCInventories.RemoveAt(index);
        }
    }

    public void AddResourceOnGlobalInventory(ResourceType type, int amount)
    {
        globalInventory.AddResource(type, amount);
    }
    public bool CanAfford(List<ConstructionData.ResourceCost> costs)
    {
        bool can = true;
        foreach (var cost in costs)
        {
            if (cityInv.GetResourceAmount(cost.type) < cost.amount)
            {
                Debug.Log($"Não tem {cost.type} suficiente para essa construção!");
                can = false;
                break;
            }
        }
        return can;
        
    }
    public void SpendResources(List<ConstructionData.ResourceCost> costs)
    {
        if (CityManager.Instance.onCity)
        {
            foreach (var cost in costs)
            {
                cityInv.AddResource(cost.type, cost.amount * -1);
            }
        }
        else {
            Debug.Log("Não pode construir durante expedições");
        }
    }
    
    // Métodos para salvar/carregar
    public void SaveResources()
    {
        // Implemente sua lógica de salvamento aqui
        // Pode serializar os RuntimeResourceData para JSON, por exemplo
    }

    public void LoadResources()
    {
        // Implemente sua lógica de carregamento aqui
        // Depois de carregar, chame UpdateAllResourcesUI()
    }
    public void trasnferFromTo(Inventory from, Inventory to, ResourceType type) {
        int transferable = Math.Min(to.GetRemainingCapacity(type), from.GetResourceAmount(type));
        to.AddResource(type, transferable);
        from.AddResource(type, transferable * -1);
    }

    public int GetPlayerAmount(ResourceType type)
    {
        return playerInv.GetResourceAmount(type);
    }

    public int GetPlayerCapacity(ResourceType type)
    {
        return playerInv.GetMaxCapacity(type);
    }

    public int GetGlobalAmount(ResourceType type)
    {
        return globalInventory.GetResourceAmount(type);
    }

    public int GetGlobalCapacity(ResourceType type)
    {
        return globalInventory.GetMaxCapacity(type);
    }

    public int GetCityAmount(ResourceType type)
    {
        return cityInv.GetResourceAmount(type);
    }

    public int GetCityCapacity(ResourceType type)
    {
        return cityInv.GetMaxCapacity(type);
    }

    public void transferToCity()
    {
        foreach (ResourceType type in Enum.GetValues(typeof(ResourceType)))
        {
            int amount = globalInventory.GetResourceAmount(type);
            cityInv.AddResource(type, amount);
            
        }
        globalInventory.reset();
        playerInv.reset();
    }

    public void IncreaseCityMaxCapacity(ResourceType type, int amount)
    {
        cityInv.IncreaseMaxCapacity(type, amount);
        UIManager.Instance.UpdateResourceUI(type);
    }
    public void IncreaseGlobalMaxCapacity(ResourceType type, int amount)
    {
        globalInventory.IncreaseMaxCapacity(type, amount);
        UIManager.Instance.UpdateResourceUI(type);
    }

    public void resetGlobalMaxCapacity()
    {
        globalInventory.resetCapacity();
    }
}
