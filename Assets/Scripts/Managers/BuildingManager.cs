using System;
using System.Collections.Generic;
using UnityEngine;

public class BuildingManager : MonoBehaviour
{
    public static BuildingManager Instance { get; private set; }

    [SerializeField] private GameObject cityGate;
    private List<BuildingController> allBuildings;
    private List<ProductionBuilding> productivesBuildings = new List<ProductionBuilding>();
    private List<StorageController> storageBuildings = new List<StorageController>();

    private void Awake()
    {
        Instance = this;
        allBuildings = new List<BuildingController>();
    }

    public void RegisterNewBuilding(BuildingController building)
    {
        allBuildings.Add(building);
        
        if (building.GetBuildingType() == BuildingType.Storage) { 
            storageBuildings.Add(building as StorageController);
        }
        else if(building is ProductionBuilding productionBuilding) {
            productivesBuildings.Add(productionBuilding);
        }
    }

    public List<ProductionBuilding> getProductivesBuildings()
    {
        return productivesBuildings;
    }

    public void OnBuildingCompleted(BuildingController building)
    {
        // Atualiza algum sistema se necessário
        //AchievementSystem.Instance.CheckBuildingAchievements(building.Data.type);
    }

    public void CloseCityGate()
    {
        cityGate.SetActive(true);
    }

    public void OpenCityGate()
    {
        cityGate.SetActive(false);
    }
    public bool isGateOpen() {
        return !cityGate.active;
    }
    public List<StorageController> getStorageBuildings()
    {
        return storageBuildings;
    }
}
