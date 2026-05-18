using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ConstructionTooltip : MonoBehaviour
{
    [Header("UI Refs")]
    public RectTransform contentPanel;
    public GameObject buildingEntryPrefab;

    public void Initialize(List<ConstructionData> availableBuildings, Transform slot)
    {
        // Limpa entradas anteriores
        foreach (Transform child in contentPanel)
        {
            Destroy(child.gameObject);
        }

        // Popula a lista
        foreach (ConstructionData building in availableBuildings)
        {
            GameObject entry = Instantiate(buildingEntryPrefab, contentPanel);
            entry.GetComponent<ConstructionEntryUI>().Setup(building, slot);
        }
    }
}
