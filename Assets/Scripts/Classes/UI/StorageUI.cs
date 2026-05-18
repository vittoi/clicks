using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StorageUI : ProductionUI
{
    [SerializeField] private StorageTypeSelectorUI typeSelector;

    private StorageController controller;

    public override void Setup(ProductionBuilding productionBuilding)
    {
        base.Setup(productionBuilding);

        controller = productionBuilding as StorageController;

        // Passa um callback customizado para a seleção
        typeSelector.Setup(controller, (selectedType) => {
            if (selectedType != controller.getType())
            {
                controller.changeType(selectedType);
                UIManager.Instance.HideStorageUI();
            }
        });
    }
}

