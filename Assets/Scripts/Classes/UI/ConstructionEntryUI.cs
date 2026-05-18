using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ConstructionEntryUI : MonoBehaviour
{
    [SerializeField] private TMP_Text _nameText;
    [SerializeField] private TMP_Text _costText;
    [SerializeField] private Button buildButton;
    [SerializeField] private Image _icon;

    private Transform slot;
    private ConstructionData data;

    public void Setup(ConstructionData data, Transform slot)
    {
        _nameText.text = data.buildingName;
        _icon.sprite = data.icon;

        string costStr = "";
        foreach (var cost in data.costs)
        {
            costStr += $"{cost.type}: {cost.amount}\n";
        }
        _costText.text = costStr;

        this.slot = slot;
        this.data = data;
        buildButton.onClick.AddListener(OnBuildClicked);
    }

    private void OnBuildClicked()
    {
        if (ResourceManager.Instance.CanAfford(data.costs))
        {
            // Instancia o prédio
            GameObject buildingObj = Instantiate(data.prefab, slot.position, Quaternion.identity);
            buildingObj.transform.parent = slot.transform.parent;
            BuildingController buildingController = buildingObj.GetComponent<BuildingController>();

            // Inicia construção
            buildingController.StartConstruction(data);

            // Gasta recursos
            ResourceManager.Instance.SpendResources(data.costs);

            // Registra no manager
            BuildingManager.Instance.RegisterNewBuilding(buildingController);

            EventManager.TriggerConstructionConcluded();

            // Fecha UI ou dá feedback
            UIManager.Instance.ConstructionHideTooltip();

            //ShowUI select type
            if (buildingController.GetBuildingType() == BuildingType.Storage)
            {
                StorageController storage = buildingController as StorageController;

                UIManager.Instance.showSelectTypeUI(storage);
            }
        }
    }


}

