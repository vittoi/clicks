using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "ResourceDatabase", menuName = "Game/Resources/Database")]
public class ResourceDatabaseSO : ScriptableObject
{
    public List<ResourceData> resources;

    public ResourceData GetData(ResourceType type)
    {
        return resources.Find(r => r.type == type);
    }
}
