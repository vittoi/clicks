using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using NaughtyAttributes;

[CreateAssetMenu(fileName = "ConstructionData", menuName = "Game/Constructions/Construction Data")]
public class ConstructionData : ScriptableObject
{
    [System.Serializable]
    public struct ResourceCost
    {
        public ResourceType type;
        public int amount;
    }
    [Header("Basic Info")]
    public BuildingType type;
    public string buildingName;
    [TextArea] public string description;
    public Sprite icon;
    public GameObject prefab;
    public bool isUnlocked = true;

    [Header("Construction")]
    public float buildTime = 30f;
    public List<ResourceCost> costs;

    [Header("Production Settings")]
    [ShowIf(EConditionOperator.Or, "IsProductionBuilding", "isStorage") ]
    public int maxWorkers = 1;
    [ShowIf("IsProductionBuilding")]
    public ToolData tool;
    [ShowIf(EConditionOperator.Or, "IsProductionBuilding", "isStorage")]
    public int capacityPerWorker;

    [Header("Storage Settings")]
    [ShowIf("isStorage")]
    public int capacity = 100;

    [Header("Housing Settings")]
    [ShowIf("IsHousing")]
    public int residentCapacity = 3;

    private bool IsProductionBuilding() => type.IsProductionBuilding();

    private bool isStorage() => type.IsStorage();
    private bool IsHousing() => type.GetCategory() == "Housing";
}
