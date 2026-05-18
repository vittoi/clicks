using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ResourceData", menuName = "Game/Resources/Resource Data")]
public class ResourceData : ScriptableObject
{
    public ResourceType type;
    public string displayName;
    [TextArea] public string description;
    public Sprite icon;
    public Color uiColor = Color.white;
    public ToolType requiredTool;
    public int baseMaxCapacity;
}
