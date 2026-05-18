using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class WorkerNPC : CharacterControllerBase
{
    private bool isTransfered = false;

    public void Initialize(ToolData tool, int id, int capacity)
    {
        this.id = $"NPC.{tool.resourceType}.{id}";
        this.currentTool = tool;
        inv = new Inventory($"NPC.{tool.resourceType}.{id}", tool.resourceType, capacity);
        ResourceManager.Instance.registerInventory(inv);
        agent = GetComponent<NavMeshAgent>();
        actionQueue = new ActionQueue(false);
    }
    void OnDestroy()
    {
        ResourceManager.Instance.unregisterInventory(inv);
    }

    public void gather(Vector3 position)
    {
        if (!IsPathValid(position))
        {
            pathError();
            return;
        }

        Process gatheringResourceProcess = new Process($"Gather {currentTool.resourceType}");

        // Sub-ação 1: Ir até recurso
        gatheringResourceProcess.AddSubAction(() =>
        {
            MoveToDestination(position, () => {
                Debug.Log("Chegou na área de recurso!");
                actionQueue.SubActionCompleted();
            });
        });

        // Sub-ação 2: Coletar até ficar cheio
        gatheringResourceProcess.AddSubAction(() =>
        {
            StartCoroutine(CollectResourceContinuously(currentTool.resourceType, () =>
            {
                if (!inv.HasSpaceFor(currentTool.resourceType))
                {
                    if (NPCManager.Instance.HasStorage())
                    {
                        StorageNPC target = NPCManager.Instance
                            .GetNearestStorage(currentTool.resourceType, transform.position);

                        if (target != null)
                        {
                            MoveToDestination(target.transform.position, () =>
                            {
                                Debug.Log($"{id} chegou ao Storage NPC");
                                ResourceManager.Instance.trasnferFromTo(inv, target.getInv(), currentTool.resourceType);

                                // Recomeça o gathering como próximo processo
                                gather(position);
                                actionQueue.SubActionCompleted();
                            });
                        }
                        else
                        {
                            Debug.LogWarning("Nenhum Storage válido encontrado.");
                            MoveToDestination(ExpeditionManager.Instance.expeditionSpawnPoint.position, () => {
                                Debug.Log($"Storage {id} retornou ao ponto de coleta!");
                                actionQueue.SubActionCompleted();
                            });
                        }
                    }
                    else
                    {
                        MoveToDestination(ExpeditionManager.Instance.expeditionSpawnPoint.position, () => {
                            Debug.Log($"Storage {id} retornou ao ponto de coleta!");
                            actionQueue.SubActionCompleted();
                        });
                    }
                }
                else
                {
                    // Ainda tem espaço, continua coletando
                    actionQueue.SubActionCompleted();
                }
            }));
        });

        actionQueue.EnqueueProcess(gatheringResourceProcess);
    }

}
