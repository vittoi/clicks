using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PopulationManager : MonoBehaviour
{
    public static PopulationManager Instance;

    [SerializeField] private float populationArrivalTime = 6f;

    private int actualPopulation = 0;
    private int availablePopulation = 0;
    private int maxPopulation = 0;
    private Coroutine populationRoutine;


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

    }

    private void Start()
    {
        StartPassivePopulationGrowth();
        updateUI();
    }


    public bool AssignWorker()
    {
        if (availablePopulation > 0)
        {
            availablePopulation--;
            updateUI();
            return true;
        }
        else
        {
            Debug.Log("Sem mão de obra disponível");
            return false;
        }
    }

    public bool UnassignWorker()
    {
        if (availablePopulation < maxPopulation)
        {
            availablePopulation++;
            updateUI();
            return true;
        }
        return false;
    }

    public int getAvailable()
    {
        return availablePopulation;
    }

    public int getMax()
    {
        return maxPopulation;
    }

    public void increaseMax(int amount) { 
        maxPopulation += amount;
        updateUI();
    }

    public void StartPassivePopulationGrowth()
    {
        if (populationRoutine != null)
            StopCoroutine(populationRoutine);

        populationRoutine = StartCoroutine(PassivePopulationGrowth());
    }

    // Coroutine que aumenta a população a cada 6 minutos
    private IEnumerator PassivePopulationGrowth()
    {
        while (true)
        {
            yield return new WaitForSeconds(populationArrivalTime);

            if (actualPopulation < maxPopulation)
            {
                increasePopulation(1);
                Debug.Log($"Novo morador chegou! População: {actualPopulation}/{maxPopulation}");
            }
        }
    }

    public void increasePopulation(int amount)
    {
        actualPopulation = Mathf.Min(actualPopulation + amount, maxPopulation);
        availablePopulation = Mathf.Min(availablePopulation + amount, maxPopulation);
        updateUI();


    }

    private void updateUI() {
        UIManager.Instance.updatePopulationUI(actualPopulation, maxPopulation, availablePopulation);
    }
}
