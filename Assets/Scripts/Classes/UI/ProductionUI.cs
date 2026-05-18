using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ProductionUI : MonoBehaviour
{
    [SerializeField] private TMP_Text nomeCasa;
    [SerializeField] private TMP_Text actualMaxText;
    [SerializeField] private Button increaseBtn;
    [SerializeField] private Button decreaseBtn;

    private ProductionBuilding actualBuilding;

    public virtual void Setup(ProductionBuilding productionBuilding) { 
        this.actualBuilding = productionBuilding;
        nomeCasa.text = productionBuilding.data.buildingName;
        updateText();
        increaseBtn.onClick.RemoveAllListeners();
        increaseBtn.onClick.AddListener(increaseWorker);
        decreaseBtn.onClick.RemoveAllListeners();
        decreaseBtn.onClick.AddListener(decreaseWorker);
    }
    private void updateText() {
        actualMaxText.text = $"{actualBuilding.actualWorkers}/{actualBuilding.data.maxWorkers}";
    }
    private void increaseWorker() {
        actualBuilding.AssignWorkers();
        updateText();
    }

    private void decreaseWorker()
    {
        actualBuilding.UnassignWorkers();
        updateText();
    }

    public void clear()
    {
        increaseBtn.onClick.RemoveAllListeners();
        decreaseBtn.onClick.RemoveAllListeners();
        actualBuilding = null;
    }
}
