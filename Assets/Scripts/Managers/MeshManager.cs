using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.AI;

public class MeshManager : MonoBehaviour
{
    public static MeshManager Instance;

    public NavMeshSurface navMeshSurface;
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // Opcional: persistir entre cenas
        }
        else
        {
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// Bake do NavMesh - chame este método após gerar ou modificar o terreno
    /// </summary>
    public void BakeNavMesh()
    {

        // Se não existir, Mostra erro
        if (navMeshSurface == null)
        {
            Debug.LogError("Configure o navMeshSurface no objeto de Managers");
        }

        // Configura o NavMeshSurface para coletar a geometria correta
        //navMeshSurface.collectObjects = CollectObjects.Children;  // Coleta todos os filhos
        //navMeshSurface.useGeometry = NavMeshCollectGeometry.PhysicsColliders;  // Usa os colliders do terreno

        // Faz o bake do NavMesh
        //navMeshSurface.BuildNavMesh();

        //Debug.Log("NavMesh atualizado com sucesso!");
    }

    // Opcional: método para atualizar o NavMesh após mudanças no terreno
    public void UpdateNavMeshAfterTerrainChange()
    {
        if (navMeshSurface != null)
        {
            navMeshSurface.RemoveData();  // Remove os dados antigos
            navMeshSurface.BuildNavMesh();  // Constrói novamente
        }
    }
}
