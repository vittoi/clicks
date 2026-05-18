using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ConstructionDatabase", menuName = "Game/Constructions/Database")]
public class ConstructionDatabaseSO : ScriptableObject
{
    public List<ConstructionData> constructions;

    public List<ConstructionData> GetAvailableBuildings()
    {
        return constructions.FindAll(c => c.isUnlocked);
    }
}
