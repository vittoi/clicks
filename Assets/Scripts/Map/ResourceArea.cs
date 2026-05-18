using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class ResourceArea : MonoBehaviour
{
    public ResourceType resourceType;
    public int maxRespawned;
    public float respawnRate; // Tempo em segundos entre spawns
    public GameObject[] resourcePrefabs; // Prefabs dos recursos que podem ser spawnados
    public Vector2 spawnAreaSize = new Vector2(20f, 20f); // Tamanho da área de spawn

    private List<ResourceNode> activeResources = new List<ResourceNode>();
    private bool _isPlayerInside = false;
    private PlayerController player;
    private Dictionary<string, WorkerNPC> workers = new Dictionary<string, WorkerNPC>();
    private float currentTime = 0;
    private bool isStarting = true;

    private GroundGenerator groundGenerator;

    void Start()
    {
        groundGenerator = GetComponent<GroundGenerator>();
        //Gera terreno
        if (groundGenerator != null)
        {
            groundGenerator.GenerateTerrain();
            // Spawn inicial de recursos
            for (int i = 0; i < maxRespawned; i++)
            {
                SpawnResource();
            }
            MeshManager.Instance.BakeNavMesh();
            isStarting = false;
        }
        
    }

    void Update()
    {
        // Verifica se precisa spawnar mais recursos

        if (activeResources.Count < maxRespawned && currentTime >= respawnRate && !isStarting )
        {
            SpawnResource();
            currentTime = 0;
        }
        if (activeResources.Count == maxRespawned) { 
            currentTime = 0;
        }
        currentTime += Time.deltaTime;
    }

    private void SpawnResource()
    {
        if (resourcePrefabs == null || resourcePrefabs.Length == 0)
        {
            Debug.LogWarning("No resource prefabs assigned to ResourceArea");
            return;
        }

        // Escolhe um prefab aleatório
        GameObject prefab = resourcePrefabs[Random.Range(0, resourcePrefabs.Length - 1)];
        float minOffsetFromCenter = 2f;
        Vector2 spawnAreaValid = new Vector2(
            Mathf.Max(0, spawnAreaSize.x / 2 - minOffsetFromCenter),
            Mathf.Max(0, spawnAreaSize.y / 2 - minOffsetFromCenter)
        );

        Vector3 spawnPosition;
        int attempts = 0;
        const int maxAttempts = 5;

        // Tenta encontrar posição válida
        do
        {
            float randX = Random.Range(-spawnAreaValid.x, spawnAreaValid.x);
            float randZ = Random.Range(-spawnAreaValid.y, spawnAreaValid.y);
            Vector3 localPos = new Vector3(randX, 0, randZ);
            float localY = groundGenerator.GetTerrainHeightAt(localPos);
            localPos.y = localY;
            spawnPosition = transform.position + localPos;
            attempts++;
        } while (attempts < maxAttempts &&
                 Vector3.Distance(spawnPosition, transform.position) < minOffsetFromCenter);

       Quaternion randomRotation = Quaternion.Euler(
           prefab.transform.rotation.eulerAngles.x, // Mantém a rotação X original
           Random.Range(0f, 360f),                  // Rotação Y aleatória (0-360 graus)
           prefab.transform.rotation.eulerAngles.z  // Mantém a rotação Z original
       );

        // Instancia o recurso com posição e rotação aleatórias
        GameObject resourceObj = Instantiate(prefab, spawnPosition, randomRotation);
        resourceObj.transform.SetParent(transform, true);

        ResourceNode resourceNode = resourceObj.GetComponent<ResourceNode>();

        if (resourceNode != null)
        {
            resourceNode.setResourceArea(this);
            activeResources.Add(resourceNode);
        }
        else
        {
            Debug.LogWarning("Resource prefab doesn't have a ResourceNode component");
            Destroy(resourceObj);
        }
    }

    public void RemoveResource(ResourceNode resource)
    {
        if (activeResources.Contains(resource))
        {
            activeResources.Remove(resource);
            Destroy(resource.gameObject);
        }
    }

    public ResourceNode FindNearestResource(Vector3 position, NavMeshAgent agent = null)
    {
        if (activeResources.Count == 0) return null;

        ResourceNode nearestValid = null;
        float minDistance = float.MaxValue;

        foreach (var resource in activeResources)
        {
            float distance = Vector3.Distance(position, resource.transform.position);

            // Primeiro verifica por distância simples
            if (distance < minDistance)
            {
                // Se tem agente, verifica se o caminho é navegável
                if (agent != null)
                {
                    NavMeshPath path = new NavMeshPath();
                    agent.CalculatePath(resource.transform.position, path);

                    if (path.status == NavMeshPathStatus.PathComplete)
                    {
                        minDistance = distance;
                        nearestValid = resource;
                    }
                }
                else
                {
                    minDistance = distance;
                    nearestValid = resource;
                }
            }
        }
        nearestValid?.setTargetForSomeone(true);
        return nearestValid;
    }

    public bool HasAvailableResources()
    {
        return activeResources.Count > 0;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            player = other.GetComponent<PlayerController>();
            _isPlayerInside = true;
            player.setActualResourceArea(this);
        }
        else if (other.CompareTag("NPC"))
        {
            WorkerNPC worker = other.GetComponent<WorkerNPC>();
            worker.setActualResourceArea(this);
            workers.Add(worker.id, worker);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            _isPlayerInside = false;
            player.setActualResourceArea(null);
        }
        else if (other.CompareTag("NPC"))
        {
            WorkerNPC worker = other.GetComponent<WorkerNPC>();
            worker.setActualResourceArea(null);
            workers.Remove(worker.id);
        }
    }

    public bool IsCharacterInside(string id)
    {
        if (id == "player")
        {
            return _isPlayerInside;
        }
        else
        {
            return workers.ContainsKey(id);
        }
    }

    public void reset()
    {
        foreach (var node in activeResources) {
            Destroy(node.gameObject);
        }
    }
}
