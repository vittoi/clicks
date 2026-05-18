using System.Collections;
using UnityEngine;

public class MapArea
{
    public int areaId = -1;
    public ResourceType type;      // 0=Default, 1=Madeira, 2=Pedra, etc
    public Vector2Int gridPos;
    public GameObject areaObject;

    public MapArea(int areaId, ResourceType type, Vector2Int gridPos)
    {
        this.areaId = areaId;
        this.type = type;
        this.gridPos = gridPos;
        this.areaObject = null;
    }

    public MapArea(int areaId, Vector2Int gridPos)
    {
        this.areaId = areaId;
        this.gridPos = gridPos;
        this.areaObject = null;
    }

}
