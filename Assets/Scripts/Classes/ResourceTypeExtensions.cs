using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class ResourceTypeExtensions
{
    public static Dictionary<ResourceType, Material> materiais = new Dictionary<ResourceType, Material>();

    public static void insertMaterials(ResourceType type, Material material)
    {
        materiais.Add(type, material);
    }

    public static Material getMaterial(this ResourceType type)
    {
        return materiais[type];
    }
    
}
