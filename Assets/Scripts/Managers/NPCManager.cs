using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class NPCManager : MonoBehaviour
{
    public static NPCManager Instance;
    public GameObject workerPrefab;
    public GameObject storagePrefab;
    public float formationSpacing = 2f;
    List<WorkerNPC> workers = new List<WorkerNPC>();
    List<StorageNPC> storages = new List<StorageNPC>();

    void Awake() => Instance = this;

    public void SpawnWorkers(int init, int count, ToolData tool, Vector3 spawnCenter, int capacity)
    {
        ResourceType type = tool.resourceType;
        for (int i = init; i < count; i++)
        {
            Vector3 spawnPos = spawnCenter + new Vector3(i * formationSpacing, 0, 0);
            GameObject worker = Instantiate(workerPrefab, spawnPos, Quaternion.identity);
            worker.GetComponent<Renderer>().material = type.getMaterial();

            WorkerNPC npc = worker.GetComponent<WorkerNPC>();
            workers.Add(npc);
            npc.Initialize(tool, i, capacity);
            ResourceManager.Instance.IncreaseGlobalMaxCapacity(type, npc.getInv().GetMaxCapacity(type));
        }
    }
    public void SpawnStorages(int init, int count, ResourceType type, Vector3 spawnCenter, int capacity, StorageController building)
    {
        for (int i = init; i < count; i++)
        {
            Vector3 spawnPos = spawnCenter + new Vector3(i * formationSpacing, 0, 0);
            GameObject storage = Instantiate(storagePrefab, spawnPos, Quaternion.identity);
            StorageNPC npc = storage.GetComponent<StorageNPC>();

            npc.setChestMaterial(type.getMaterial());
            storages.Add(npc);
            npc.Initialize(type, i, capacity, building);
            ResourceManager.Instance.IncreaseGlobalMaxCapacity(type, npc.getInv().GetMaxCapacity(type));
        }
    }
    public StorageNPC GetNearestStorage(ResourceType resourceType, Vector3 fromPos)
    {
        StorageNPC nearest = null;
        float shortest = float.MaxValue;

        foreach (var storage in storages)
        {
            if (storage.getType() != resourceType || !storage.hasSpace(resourceType)) continue;

            float dist = Vector3.Distance(fromPos, storage.transform.position);
            if (dist < shortest)
            {
                nearest = storage;
                shortest = dist;
            }
        }

        return nearest;
    }
    public void startNPCsRoutines()
    {
        foreach (var worker in workers)
        {
            ResourceArea targetArea = ExpeditionManager.Instance.resourceAreas
                .FirstOrDefault(area => area.resourceType == worker.currentTool.resourceType);
            if (targetArea != null)
            {
                worker.gather(targetArea.transform.position + new Vector3(0, 0, 1f));
            }
        }
        foreach (StorageNPC storage in storages)
        {
            ToolController tool = ExpeditionManager.Instance.tools
                .FirstOrDefault(tool => tool.getType() == storage.getType());
            if (tool != null)
            {
                storage.toEntrance(tool.getStoragePointPosition()+ new Vector3(0,0,1f));
            }
        }
    }

    public void clearNPCs() {
        foreach (var worker in workers) {
            Destroy(worker.gameObject);
        }
        workers.Clear();
        foreach (var storage in storages)
        {
            storage.transferToParent();
            Destroy(storage.gameObject);
        }
        storages.Clear();
    }

    public bool HasStorage()
    {
        return storages.Count >0;
    }

}
