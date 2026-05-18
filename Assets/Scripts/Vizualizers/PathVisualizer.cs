// Adicione este script no seu Player (ou no mesmo GameObject do NavMeshAgent)
using UnityEngine.AI;
using UnityEngine;
using System.Collections;

public class PathVisualizer : MonoBehaviour
{
    public static PathVisualizer Instance;

    private NavMeshAgent agent;
    private LineRenderer line;
    private Coroutine updatePathCoroutine;

    [Header("Visual")]
    public float lineHeight = 0.1f;
    public Color pathColor = Color.green;


    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

        updatePathCoroutine = null;
    }



    private void SetupLineRenderer(LineRenderer lineRenderer)
    {
        lineRenderer.startWidth = 0.06f;
        lineRenderer.endWidth = 0.06f;
        lineRenderer.material = new Material(Shader.Find("Sprites/Default"));
        lineRenderer.startColor = pathColor;
        lineRenderer.endColor = pathColor;
        lineRenderer.enabled = false;
    }

    public void DrawPath()
    {
        Vector3[] corners = agent.path.corners;
        Vector3[] visualPoints = new Vector3[corners.Length];

        for (int i = 0; i < corners.Length; i++)
        {
            visualPoints[i] = corners[i] + Vector3.up * (lineHeight);
        }

        line.positionCount = visualPoints.Length;
        line.SetPositions(visualPoints);
        line.enabled = true;

    }

    private IEnumerator UpdatePathCoroutine()
    {
        while (agent != null && line != null)
        {
            if (agent.hasPath && agent.path.corners.Length > 1)
            {
                DrawPath();
            }
            else
            {
                line.enabled = false;
            }
            yield return new WaitForSeconds(0.1f); // Atualiza a cada 0.1 seg
        }
    }

    public void setAgent(NavMeshAgent agent)
    {
        this.agent = agent;
        canStartCoroutine();
    }

    private void canStartCoroutine()
    {
        if (updatePathCoroutine == null) {
            updatePathCoroutine = StartCoroutine(UpdatePathCoroutine());
        }
    }

    public void setLine(Transform lines){
        GameObject lineObj = new GameObject("PathLine");
        lineObj.transform.parent = lines;
        line = lineObj.AddComponent<LineRenderer>();
        SetupLineRenderer(line);
        canStartCoroutine();
    }
}
