
using UnityEngine;

[CreateAssetMenu(fileName = "ToolData", menuName = "Game/Tools/Tool Data")]
public class ToolData : ScriptableObject
{
    public string toolID;
    public ToolType toolType;
    public ResourceType resourceType;
    public int collectionPerSecond;
    public GameObject pickupEffect;

}
