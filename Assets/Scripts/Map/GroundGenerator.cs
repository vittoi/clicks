using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshCollider))]
public class GroundGenerator : MonoBehaviour
{
    [Header("Terrain Settings")]
    public float noiseScale = 0.1f;//O Tanto que o noise vai influenciar quando for deifnir a altura
    public float heightScale = 15f; // A altura fica entre 0 e o valor, ou fazer subtracao para ficar entre -valor/2 até valor/2
    public float edgeFalloffIntensity = 2f;//Manter as bordas em 0 e poder subir mais pro centro
    public int resolution = 40;

    [Header("Resource Adaptation")]
    public bool alignResourcesToTerrain = true;
    public float resourceMaxSlope = 30f;

    private Mesh terrainMesh;
    private Vector3[] vertices;

    public void GenerateTerrain()
    {
        // Configuração inicial
        MeshFilter meshFilter = GetComponent<MeshFilter>();
        if (meshFilter == null) meshFilter = gameObject.AddComponent<MeshFilter>();

        terrainMesh = new Mesh();
        terrainMesh.name = "ProcTerrain_" + System.Guid.NewGuid(); // Nome único

        // Aumente a resolução para melhor detalhamento
        resolution = Mathf.Clamp(resolution, 10, 200);

        // Geração de vértices com Perlin Noise
        vertices = new Vector3[(resolution + 1) * (resolution + 1)];
        Vector2[] uvs = new Vector2[vertices.Length];

        for (int z = 0, i = 0; z <= resolution; z++)
        {
            for (int x = 0; x <= resolution; x++, i++)
            {
                // Coordenadas normalizadas (0 a 1)
                float xNorm = x / (float)resolution;
                float zNorm = z / (float)resolution;

                // Aplicar Perlin Noise com múltiplas camadas para detalhe
                float noiseValue = Mathf.PerlinNoise(
                    xNorm * noiseScale,
                    zNorm * noiseScale
                );

                // Suavização de bordas mais intensa
                Vector2 center = new Vector2(0.5f, 0.5f);
                float distToCenter = Vector2.Distance(new Vector2(xNorm, zNorm), center);
                float edgeFactor = Mathf.Pow(1 - Mathf.Clamp01(distToCenter * 2f), edgeFalloffIntensity);

                vertices[i] = new Vector3(
                    xNorm - 0.5f,
                    (noiseValue * heightScale * edgeFactor),
                    zNorm - 0.5f
                );

                uvs[i] = new Vector2(xNorm, zNorm);
            }
        }

        // Geração de triângulos (otimizada)
        int[] triangles = new int[resolution * resolution * 6];
        for (int ti = 0, vi = 0, y = 0; y < resolution; y++, vi++)
        {
            for (int x = 0; x < resolution; x++, ti += 6, vi++)
            {
                triangles[ti] = vi;
                triangles[ti + 1] = vi + resolution + 1;
                triangles[ti + 2] = vi + 1;
                triangles[ti + 3] = vi + 1;
                triangles[ti + 4] = vi + resolution + 1;
                triangles[ti + 5] = vi + resolution + 2;
            }
        }

        // Atribuição ao mesh
        terrainMesh.vertices = vertices;
        terrainMesh.uv = uvs;
        terrainMesh.triangles = triangles;
        terrainMesh.RecalculateNormals();
        terrainMesh.RecalculateBounds();

        meshFilter.mesh = terrainMesh;

        // Atualizar collider apenas se necessário
        MeshCollider collider = GetComponent<MeshCollider>();
        if (collider != null)
        {
            collider.sharedMesh = null;
            collider.sharedMesh = terrainMesh;
        }
    }

    public float GetTerrainHeightAt(Vector3 position)
    {
        // Converter posição mundial para local
        Vector3 localPos = transform.InverseTransformPoint(position);

        // Normalizar para coordenadas da grade (0-1)
        float normalizedX = Mathf.Clamp01(localPos.x + 0.5f);
        float normalizedZ = Mathf.Clamp01(localPos.z + 0.5f);

        // Mapear para índices da grade
        float gridX = normalizedX * resolution;
        float gridZ = normalizedZ * resolution;

        int indexX = Mathf.FloorToInt(gridX);
        int indexZ = Mathf.FloorToInt(gridZ);
        int index = indexZ * (resolution + 1) + indexX;

        // Garantir índices válidos
        if (index < 0 || index >= vertices.Length - resolution - 2)
            return position.y;

        // Interpolação bilinear
        float fracX = gridX - indexX;
        float fracZ = gridZ - indexZ;

        Vector3 v1 = vertices[index];
        Vector3 v2 = vertices[index + 1];
        Vector3 v3 = vertices[index + resolution + 1];
        Vector3 v4 = vertices[index + resolution + 2];

        Vector3 top = Vector3.Lerp(v1, v2, fracX);
        Vector3 bottom = Vector3.Lerp(v3, v4, fracX);
        Vector3 heightVec = Vector3.Lerp(top, bottom, fracZ);

        return transform.TransformPoint(heightVec).y;
    }

    public bool IsPositionOnSlope(Vector3 position)
    {
        // Converter posição mundial para local
        Vector3 localPos = transform.InverseTransformPoint(position);

        // Obter normal do terreno na posição
        Vector3 normal = GetTerrainNormalAt(localPos);

        // Calcular inclinação
        float slopeAngle = Vector3.Angle(normal, Vector3.up);
        return slopeAngle > resourceMaxSlope;
    }

    private Vector3 GetTerrainNormalAt(Vector3 localPosition)
    {
        // Implementação similar à GetTerrainHeightAt, mas retorna a normal
        // (Código simplificado para exemplo)
        return Vector3.up;
    }
    private void OnDrawGizmos()
    {
        if (terrainMesh == null) return;

        Vector3[] verts = terrainMesh.vertices;
        int[] tris = terrainMesh.triangles;

        for (int i = 0; i < tris.Length; i += 3)
        {
            Vector3 v1 = transform.TransformPoint(verts[tris[i]]);
            Vector3 v2 = transform.TransformPoint(verts[tris[i + 1]]);
            Vector3 v3 = transform.TransformPoint(verts[tris[i + 2]]);

            // Calcular centro do triângulo
            Vector3 center = (v1 + v2 + v3) / 3f;

            // Colorir baseado na posição ou altura
            float hue = (center.x + center.z) / 40f;
            Gizmos.color = Color.HSVToRGB(hue % 1f, 0.8f, 0.8f);

            // Desenhar triângulo preenchido com transparência
            Gizmos.DrawLine(v1, v2);
            Gizmos.DrawLine(v2, v3);
            Gizmos.DrawLine(v3, v1);
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (terrainMesh == null) return;

        Vector3[] verts = terrainMesh.vertices;

        Gizmos.color = Color.red;
        foreach (Vector3 vert in verts)
        {
            Gizmos.DrawSphere(transform.TransformPoint(vert), 0.05f);
        }
    }
}