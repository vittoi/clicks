using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GlobalResourcesUI : MonoBehaviour, IResourcesUI
{
    [Header("Resource UI")]
    [SerializeField] private TMP_Text _woodText;
    [SerializeField] private TMP_Text _stoneText;

    [SerializeField] private Dictionary<ResourceType, TMP_Text> resourceTextMap;
    public void InitializeTexts()
    {
        resourceTextMap = new Dictionary<ResourceType, TMP_Text>
        {
            { ResourceType.Wood, _woodText },
            { ResourceType.Stone, _stoneText }
        };
    }
    public void updateAllUI()
    {
        foreach (ResourceType type in Enum.GetValues(typeof(ResourceType)))
        {
            updateUI(type);
        }
    }
    public void updateUI(ResourceType type)
    {
        if (resourceTextMap == null) InitializeTexts();
        if (resourceTextMap.TryGetValue(type, out TMP_Text textElement))
        {
            int amount = ResourceManager.Instance.GetGlobalAmount(type);
            int capacity = ResourceManager.Instance.GetGlobalCapacity(type);
            textElement.text = $"{type}: {amount} / {capacity}";
        }
    }

    
}
