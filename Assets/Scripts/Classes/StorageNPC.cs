using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UIElements;

public class StorageNPC : CharacterControllerBase
{
    private ResourceType type;
    [SerializeField] private GameObject person;
    [SerializeField] private GameObject chest;
    private StorageController parentBuilding;
    public void Initialize(ResourceType type, int id, int capacity, StorageController building)
    {
        this.id = $"NPCStorage.{type}.{id}";
        inv = new Inventory($"NPCStorage.{type}.{id}", type, capacity);
        ResourceManager.Instance.registerInventory(inv);
        agent = GetComponent<NavMeshAgent>();
        actionQueue = new ActionQueue(false);
        this.type = type;
        parentBuilding = building;
    }
    void OnDestroy()
    {
        ResourceManager.Instance.unregisterInventory(inv);
    }
    public bool hasSpace(ResourceType type) { 
        return inv.HasSpaceFor(type);
    }
    public void toEntrance(Vector3 position)
    {
        if (!IsPathValid(position))
        {
            pathError();
            return;
        }

        Process standby = new Process($"StorageStandby_{id}");

        standby.AddSubAction(() => {
            MoveToDestination(position, onArrival: () =>
            {
                Debug.Log("Armazém chegou ao ponto de espera perto do recurso");
                actionQueue.SubActionCompleted();
            });
        });

        standby.AddSubAction(() => {
            StartCoroutine(WaitForFullInventory(() => {
                actionQueue.SubActionCompleted();
            }));
        });

        standby.AddSubAction(() => {
            // Quando estiver cheio, vai até o portal ou ponto de retorno
            MoveToDestination(ExpeditionManager.Instance.expeditionSpawnPoint.position, () => {
                Debug.Log($"Storage {id} retornou ao ponto de coleta!");
                actionQueue.SubActionCompleted();
            });
        });

        actionQueue.EnqueueProcess(standby);
    }

    private IEnumerator WaitForFullInventory(Action onReady)
    {
        Debug.Log("NPC de armazenamento aguardando encher...");

        // Espera até inventário estar cheio (modo passivo, pode expandir se quiser)
        while (inv.GetRemainingCapacity(type) > 0 && !actionQueue.IsInterrupted())
        {
            yield return null;
        }

        onReady?.Invoke();
    }

    public void setChestMaterial(Material material)
    {
        chest.GetComponent<Renderer>().material = material;
    }

    public ResourceType getType()
    {
        return type;
    }

    public void transferToParent() {
        ResourceManager.Instance.trasnferFromTo(inv, parentBuilding.getInv(), type);
    }
}
