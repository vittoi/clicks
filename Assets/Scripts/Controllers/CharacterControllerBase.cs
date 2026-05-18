using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public abstract class CharacterControllerBase : MonoBehaviour
{
    public string id;
    protected NavMeshAgent agent;
    protected ActionQueue actionQueue;
    [HideInInspector] public ToolData currentTool;
    protected Inventory inv;
    private ResourceNode targetResource;

    private int amountCollected = 0;

    [Header("Movement Settings")]
    public float defaultStoppingRadius = 1.6f;

    private ResourceArea actualResourceArea = null;

    protected IEnumerator CollectResourceContinuously(ResourceType resource, Action onComplete)
    {
        while (actionQueue != null && !actionQueue.IsInterrupted() &&
           actualResourceArea != null && actualResourceArea.IsCharacterInside(id) &&
           inv.HasSpaceFor(resource))
        {
            yield return MineResource(resource, null, -1); // -1 = modo contínuo

            // Verifica se foi interrompido durante o MineResource
            if (actionQueue != null && actionQueue.IsInterrupted())
                break;

            yield return null;
        }
        onComplete?.Invoke();
    }

    protected IEnumerator CollectSpecificAmount(ResourceType resource, int amount, Action onComplete)
    {
        amountCollected = 0;

        while (amountCollected < amount &&
               actualResourceArea != null &&
               actualResourceArea.IsCharacterInside(id) &&
               inv.HasSpaceFor(resource))
        {
            yield return MineResource(resource, null, amount);
            yield return null;
        }

        Debug.Log($"Coleta concluída. Total coletado: {amountCollected}/{amount}");
        onComplete?.Invoke();
    }

    public IEnumerator MineResource(ResourceType resourceType, Action onComplete, int targetAmount = -1)
    {
        // Verifica se está em uma área de recursos válida
        if (actualResourceArea == null || actualResourceArea.resourceType != resourceType)
        {
            Debug.Log("Não está em uma área de recursos adequada");
            onComplete?.Invoke();
            yield break;
        }

        // Encontra o recurso mais próximo
        ResourceNode targetResource = actualResourceArea.FindNearestResource(transform.position);
        if (targetResource == null)
        {
            Debug.Log("Nenhum recurso disponível na área");
            onComplete?.Invoke();
            yield break;
        }

        // Variável para controlar se chegou ao destino
        bool hasArrived = false;

        // Usa sua função existente para mover até o recurso
        MoveToDestination(targetResource.transform.position, () => {
            hasArrived = true;
        });

        // Espera até chegar no recurso
        while (!hasArrived && targetResource != null)
        {
            // Verifica se o recurso ainda existe (pode ter sido coletado por outro NPC)
            if (targetResource == null || targetResource.getCurrentResources() <= 0)
            {
                // Encontra um novo recurso se o atual foi coletado
                targetResource = actualResourceArea.FindNearestResource(transform.position, agent);
                if (targetResource != null)
                {
                    hasArrived = false;
                    MoveToDestination(targetResource.transform.position, () => {
                        hasArrived = true;
                    });
                }
            }
            yield return null;
        }

        // Se chegou no recurso e ele ainda existe
        if (targetResource != null && targetResource.getCurrentResources() > 0)
        {
            // Começa a coleta
            yield return CollectFromNode(targetResource, onComplete, targetAmount);
        }
        else
        {
            onComplete?.Invoke();
        }
    }

    private IEnumerator CollectFromNode(ResourceNode resourceNode, Action onComplete, int targetAmount = -1)
    {
        float collectionTime = 0f;
        bool isCollecting = true;

        while (isCollecting && resourceNode != null && inv.HasSpaceFor(resourceNode.resourceType))
        {
            if (targetAmount < 0 && actionQueue != null && actionQueue.IsInterrupted())
            {
                isCollecting = false;
                break;
            }
            if (this.IsStopped())
            {
                collectionTime += Time.deltaTime;
                if (collectionTime >= 1f)
                {
                    int toCollect;
                    if (targetAmount < 0) {
                        toCollect = currentTool.collectionPerSecond;
                    }
                    else { 
                        toCollect = Mathf.Min(currentTool.collectionPerSecond, targetAmount - amountCollected);

                    }
                    if (id != "player") // NPCs coletam mais devagar
                        toCollect = (int)(toCollect * 0.5f);

                    // Coleta do nó de recurso
                    int actuallyCollected = resourceNode.gatherResources(toCollect);

                    if (actuallyCollected > 0)
                    {
                        inv.AddResource(resourceNode.resourceType, actuallyCollected);
                        ResourceManager.Instance.AddResourceOnGlobalInventory(resourceNode.resourceType, actuallyCollected);
                        amountCollected += actuallyCollected;
                    }
                    else
                    {
                        // Recurso acabou
                        isCollecting = false;
                    }

                    collectionTime = 0f;
                }
            }
            else
            {
                collectionTime = 0f;
            }

            // Verifica se ainda está na área de recurso
            isCollecting = isCollecting && (actualResourceArea != null && actualResourceArea.IsCharacterInside(id));
            yield return null;
        }

        // Se ainda tem espaço no inventário e está na área, procura outro recurso
        if (actualResourceArea != null && 
            actualResourceArea.IsCharacterInside(id) && 
            inv.HasSpaceFor(resourceNode.resourceType) &&
            (targetAmount <= 0 || amountCollected < targetAmount) &&
            !actionQueue.IsInterrupted())
        {
            yield return MineResource(resourceNode.resourceType, onComplete);
        }
        else
        {
            if (resourceNode != null && resourceNode.getCurrentResources() > 0) {
                resourceNode.setTargetForSomeone(false);
            }
            onComplete?.Invoke();
        }
    }

    protected void pathError()
    {
        Debug.LogWarning("Caminho bloqueado! Ação não adicionada à fila.");
        //TODO som e mensagem
    }

    public void MoveToDestination(Vector3 destination, Action onArrival = null)
    {
        if (agent == null || !agent.isActiveAndEnabled)
        {
            Debug.LogError("NavMeshAgent não configurado!", gameObject);
            onArrival?.Invoke();
            return;
        }

        agent.SetDestination(destination);

        StartCoroutine(CheckDestinationReached(destination, onArrival));
        Debug.Log($"Movendo para: {destination}");

    }
    protected IEnumerator CheckDestinationReached(Vector3 destination, Action onArrival)
    {
        float timer = 0;
        const float maxStuckTime = 5f;
        Vector3 lastPosition = transform.position;
        float stuckThreshold = agent.radius * 2f;

        while (agent.pathPending ||
              Vector3.Distance(transform.position, destination) > defaultStoppingRadius)
        {
            // Verifica se está preso
            if (Vector3.Distance(transform.position, lastPosition) < stuckThreshold)
            {
                timer += Time.deltaTime;
                if (timer >= maxStuckTime)
                {
                    // Tenta encontrar novo recurso
                    destination = actualResourceArea.transform.position;
                    ResourceNode newTarget = actualResourceArea.FindNearestResource(transform.position, agent);
                    if (newTarget != null && newTarget != targetResource)
                    {
                        destination = newTarget.transform.position;
                        agent.SetDestination(destination);
                        timer = 0;
                    }
                    else
                    {
                        agent.SetDestination(destination);
                        timer = 0;
                        Debug.Log("Personagem Preso! Voltando para o centro.");
                    }
                }
            }
            else
            {
                timer = 0;
                lastPosition = transform.position;
            }

            yield return null;
        }
        onArrival?.Invoke();
    }

    public bool IsStopped()
    {
        return agent.velocity.sqrMagnitude < 0.1f;
    }

    public void setActualResourceArea(ResourceArea resourceArea)
    {
        actualResourceArea = resourceArea;
    }

    public bool IsPathValid(Vector3 destination)
    {
        NavMeshHit navHit;
        if (NavMesh.Raycast(this.transform.position, destination, out navHit, NavMesh.AllAreas))
        {
            Collider[] colliders = Physics.OverlapSphere(navHit.position, 1.0f);
            foreach (var collider in colliders)
            {
                if (collider.GetComponent<GateController>() != null)
                    return false;
            }
        }
        return true;
    }

    public bool HasToolFor(ResourceType resourceType)
    {
        return currentTool != null && currentTool.resourceType == resourceType;
    }

    public Inventory getInv() {
        return inv;
    }
}

