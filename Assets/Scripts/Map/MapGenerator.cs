using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class MapGenerator : MonoBehaviour
{
    [Serializable]
    public class ResourceEntry
    {
        public ResourceType resourceType;
        public GameObject prefab;
        public int limit;
    }

    [Header("Map Settings")]
    public int maxDepth = 2;       // Profundidade máxima (linhas para cima)
    public int matrixSize = 7;     //Sempre será impar para ter meio
    public Vector2Int unityDimension = new Vector2Int(20, 20);

    [Header("Resource Settings")]
    public List<ResourceEntry> resourceEntryList = new List<ResourceEntry>();

    [Header("Prefabs")]
    public GameObject defaultAreaPrefab;  // Prefab do terreno padrão
    public Transform areasParent;         // Parent para organizar as áreas

    private Dictionary<Vector2Int, MapArea> mapGrid = new Dictionary<Vector2Int, MapArea>();
    private Vector2Int defaultPosition;  // (linha, coluna) - linha 0 é a base e a coluna e o meio de uma matriz sempre impar
    
    private Dictionary<ResourceType, int> resourceLimits = new Dictionary<ResourceType, int>();
    private Dictionary<ResourceType, GameObject> areaPrefabs = new Dictionary<ResourceType, GameObject>();


    void Start()
    {
        foreach (var entry in resourceEntryList)
        {
            resourceLimits[entry.resourceType] = entry.limit;
            areaPrefabs[entry.resourceType] = entry.prefab;
        }

        if (matrixSize % 2 == 0) {
            matrixSize -= 1;
        }
        defaultPosition = new Vector2Int(0, (int)Math.Floor((double)(matrixSize / 2)));

        GenerateMap();
    }

    [ContextMenu("Generate Map")]
    public void GenerateMap()
    {
        ClearMap();
        CreateDefaultArea();
        PlaceResourceAreas();
        InstantiateAreas();
        Debug.Log($"Mapa gerado! Total de áreas: {mapGrid.Count}");
    }

    /// <summary>
    /// Cria a área padrão na posição (0,0)
    /// </summary>
    private void CreateDefaultArea()
    {
        MapArea defaultArea = new MapArea(0, defaultPosition);
        mapGrid[defaultPosition] = defaultArea;
        Debug.Log($"DefaultArea criada na posição {defaultPosition}");
    }

    /// <summary>
    /// Posiciona as áreas de recurso respeitando os limites
    /// </summary>
    private void PlaceResourceAreas()
    {
        //Pega os limites do Extensions que será carregado pelo GameManager, passa por cada recurso do dicionario e se criado diminui o valor, até chegar em 0 todos
        // Lista de recursos disponíveis (copia das configurações)
        bool moreToSpawn = true;
        Dictionary<ResourceType, int> maxSpawn = new Dictionary<ResourceType, int>(resourceLimits);
        while(moreToSpawn) { //Enquanto tiver algum recurso do dicionario com valor >0 ou availablePositions = 0;
       
            // Lista de posições disponíveis para preencher
            List<Vector2Int> availablePositions = GetAvailablePositions();
            if (availablePositions.Count == 0) {
                moreToSpawn = false;
                break;
            }
            // Embaralha as posições para ter uma distribuição aleatória
            ShuffleList(availablePositions);

            List<ResourceType> validResources = new List<ResourceType>();
       
            // Para cada posição disponível, decide qual recurso colocar
            foreach (Vector2Int pos in availablePositions)
            {
                foreach (ResourceType type in maxSpawn.Keys)
                {
                    if (maxSpawn[type] > 0)
                    {
                        validResources.Add(type);
                    }
                }

                if (validResources.Count == 0) {
                    moreToSpawn = false;
                    break;
                }
                // Escolhe um recurso aleatório
                ResourceType chosenResource = validResources[UnityEngine.Random.Range(0, validResources.Count)];

                // Cria a área
                MapArea area = new MapArea(maxSpawn[chosenResource], chosenResource, pos);
                mapGrid[pos] = area;
                maxSpawn[chosenResource]--;

                Debug.Log($"Área de recurso {chosenResource} (Criada na posição {pos}");
                validResources.Clear();
            }
        }
    }

    /// <summary>
    /// Retorna todas as posições disponíveis para colocar recursos
    /// </summary>
    private List<Vector2Int> GetAvailablePositions()
    {
        List<Vector2Int> positions = new List<Vector2Int>();

        for (int row = 0; row <= maxDepth; row++)
        {
            
            for (int col = Math.Max(0,defaultPosition.y - maxDepth); col <= Math.Min(defaultPosition.y + maxDepth, matrixSize-1); col++)
            {
                Vector2Int pos = new Vector2Int(row, col);

                // Ignora a posição do default (0,0)
                if (pos == defaultPosition) continue;

                // Verifica se a posição é válida (conectada ao mapa)
                if (IsPositionValid(pos))
                {
                    positions.Add(pos);
                }
            }
        }

        return positions;
    }

    /// <summary>
    /// Verifica se uma posição é válida (conectada ao mapa existente)
    /// </summary>
    private bool IsPositionValid(Vector2Int pos)
    {
        // Se já está no mapa, não é "disponível"
        if (mapGrid.ContainsKey(pos)) return false;

        // Verifica se a posição tem pelo menos um vizinho já existente
        List<Vector2Int> neighbors = new List<Vector2Int>();
        
        if (pos.x - 1 >= 0)
            neighbors.Add(new Vector2Int(pos.x - 1, pos.y));     // Embaixo
        if (pos.x + 1 < matrixSize)
            neighbors.Add(new Vector2Int(pos.x + 1, pos.y));     // Em cima
        if (pos.y - 1 >= 0)
            neighbors.Add(new Vector2Int(pos.x, pos.y - 1));     // Esquerda
        if (pos.y + 1 < matrixSize)
            neighbors.Add(new Vector2Int(pos.x, pos.y + 1));     // Direita
        

        foreach (Vector2Int neighbor in neighbors)
        {
            if (mapGrid.ContainsKey(neighbor))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Instancia os GameObjects das áreas no mundo
    /// </summary>
    private void InstantiateAreas()
    {
        if (areasParent == null)
        {
            GameObject parentObj = new GameObject("Areas");
            areasParent = parentObj.transform;
        }

        foreach (MapArea area in mapGrid.Values)
        {
            GameObject prefabToInstantiate = null;

            if (area.areaId == 0)
            {
                prefabToInstantiate = defaultAreaPrefab;
            }
            else
            {
                // Procura o prefab correspondente ao tipo
                prefabToInstantiate = areaPrefabs[area.type];
            }

            if (prefabToInstantiate != null)
            {
                // Calcula a posição mundial (cada área tem 20x20 unidades)
                Vector3 worldPosition = new Vector3(
                    area.gridPos.y * unityDimension.y,  // Coluna * largura da área
                    0f,
                    area.gridPos.x * unityDimension.x   // Linha * profundidade da área
                );

                GameObject areaObj = Instantiate(prefabToInstantiate, worldPosition, Quaternion.identity, areasParent);
                areaObj.name = $"Area_{area.areaId}_{area.type}_{area.gridPos.x}_{area.gridPos.y}";
                area.areaObject = areaObj;
            }
        }
    }

    /// <summary>
    /// Limpa o mapa atual
    /// </summary>
    private void ClearMap()
    {
        mapGrid.Clear();

        if (areasParent != null)
        {
            for (int i = areasParent.childCount - 1; i >= 0; i--)
            {
                DestroyImmediate(areasParent.GetChild(i).gameObject);
            }
        }
    }

    /// <summary>
    /// Embaralha uma lista (Fisher-Yates)
    /// </summary>
    private void ShuffleList<T>(List<T> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            T temp = list[i];
            int randomIndex = UnityEngine.Random.Range(i, list.Count);
            list[i] = list[randomIndex];
            list[randomIndex] = temp;
        }
    }

}