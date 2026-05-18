using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class BuildingTypeExtensions
{
    public static bool IsProductionBuilding(this BuildingType type)
    {
        switch (type)
        {
            case BuildingType.Lenhador:
            case BuildingType.Pedraria:
                return true;
            default:
                return false;
        }
    }

    public static bool IsStorage(this BuildingType type)
    {
        if (type == BuildingType.Storage)
        {
            return true;
        }
        return false;
    }

    public static ResourceType? GetPrimaryResource(this BuildingType type)
    {
        return type switch
        {
            BuildingType.Lenhador => ResourceType.Wood,
            BuildingType.Pedraria => ResourceType.Stone,
            _ => null
        };
    }

    public static string GetCategory(this BuildingType type)
    {
        if (type == BuildingType.Storage)
            return "Storage";

        if (type.IsProductionBuilding())
            return "Production";

        return "Special";
    }
}
