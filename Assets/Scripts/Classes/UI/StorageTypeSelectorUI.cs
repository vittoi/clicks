using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using System.Collections.Generic;

public class StorageTypeSelectorUI : MonoBehaviour
{
    [SerializeField] private TMP_Dropdown changeType;
    [SerializeField] private Button changeBtn;

    private StorageController controller;
    private Action<ResourceType> onTypeSelectedCallback;

    public void Setup(StorageController storage, Action<ResourceType> onTypeSelected)
    {
        controller = storage;
        onTypeSelectedCallback = onTypeSelected == null ? (selected) => { 
            UIManager.Instance.HideSelectTypeUI(); 
            controller.InitializeStorage(selected); 
        } : onTypeSelected;

        PopulateDropdownWithResourceTypes();

        changeBtn.onClick.RemoveAllListeners();
        changeBtn.onClick.AddListener(() => {
            var selected = (ResourceType)changeType.value;
            onTypeSelectedCallback?.Invoke(selected);
        });
    }

    private void PopulateDropdownWithResourceTypes()
    {
        changeType.ClearOptions();
        var resourceNames = new List<string>();
        foreach (ResourceType type in Enum.GetValues(typeof(ResourceType)))
        {
            resourceNames.Add(type.ToString());
        }

        changeType.AddOptions(resourceNames);

        if (controller != null)
        {
            changeType.value = (int)controller.getType();
        }
        else
        {
            changeType.value = 0;
        }

        changeType.RefreshShownValue();
    }
}
