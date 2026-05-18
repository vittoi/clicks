using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "GameDatabase", menuName = "Game")]
public class GameDatabase : ScriptableObject
{
    public ConstructionDatabaseSO constructionDB;
    public ResourceDatabaseSO resourcesDB;
}

