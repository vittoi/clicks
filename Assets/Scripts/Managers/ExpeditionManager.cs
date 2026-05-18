using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExpeditionManager : MonoBehaviour
{
    public static ExpeditionManager Instance;
    public List<ResourceArea> resourceAreas; // Áreas de recursos mapeadas por tipo
    public List<ToolController> tools;
    public Transform expeditionSpawnPoint; // Ponto de reunião dos NPCs
    
    private bool onExpedition;
    private Dictionary<ResourceType, int> globalCapacity;

    void Awake() => Instance = this;

    private void Start()
    {
        onExpedition = false;
    }

    public void StartExpedition()
    {
        onExpedition = true;
        UIManager.Instance.HideAllPanels();
        ResourceManager.Instance.resetGlobalMaxCapacity();
        BuildingManager.Instance.CloseCityGate();
        SpawnExpeditionWorkers();
        setGlobalInventory();
        NPCManager.Instance.startNPCsRoutines();
        UIManager.Instance.toggleExpeditionUI();

    }

    private void setGlobalInventory()
    {
        foreach (ResourceType type in Enum.GetValues(typeof(ResourceType)))
        {
            ResourceManager.Instance.IncreaseGlobalMaxCapacity(type, ResourceManager.Instance.GetPlayerCapacity(type));
        }
    }

    private void SpawnExpeditionWorkers()
    {
        var productiveBuildings = BuildingManager.Instance.getProductivesBuildings();

        Dictionary<ResourceType, int> map = new Dictionary<ResourceType, int>();
        Dictionary<ResourceType, Vector3> mapPos = new Dictionary<ResourceType, Vector3>();
        expeditionSpawnPoint.position -= new Vector3(0, 0, 2f);

        foreach (var building in productiveBuildings)
        {
            ResourceType type = building.data.tool.resourceType;
            
            int start = 0;

            if (!map.ContainsKey(type))
            {
                map.Add(type, building.actualWorkers);
                mapPos[type] = expeditionSpawnPoint.position += new Vector3(0, 0, 1f);
            }
            else {
                start = map[type];
                map[type] += building.actualWorkers;
            }
            int end = start + building.actualWorkers;

            NPCManager.Instance.SpawnWorkers(start, end, building.data.tool, mapPos[type], building.data.capacityPerWorker);
            
        }
        foreach (var building in BuildingManager.Instance.getStorageBuildings())
        {
            ResourceType type = building.getType();
            int start = 0;

            if (!map.ContainsKey(type))
            {
                map.Add(type, building.actualWorkers);
                mapPos[type] = expeditionSpawnPoint.position += new Vector3(0, 0, 1f);
            }
            else
            {
                start = map[type];
                map[type] += building.actualWorkers;
            }
            int end = start + building.actualWorkers;

            NPCManager.Instance.SpawnStorages(start, end, type, mapPos[type], building.data.capacityPerWorker, building);

        }
    }

    public bool getOnExpedition() {
        return onExpedition;
    }
    public void endExpedition()
    {
        onExpedition = false;
        resetAreas();
        NPCManager.Instance.clearNPCs();
        ResourceManager.Instance.transferToCity();
        UIManager.Instance.toggleExpeditionUI();
        
    }

    public void resetAreas()
    {
        foreach (var area in resourceAreas) {
            area.reset();
        }
    }
}
