using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProductionBuilding : BuildingController
{
    public int actualWorkers = 0;
    public void AssignWorkers() {
        if (actualWorkers < data.maxWorkers && PopulationManager.Instance.AssignWorker())
        {
            actualWorkers++;
        }
        
    }
    public void UnassignWorkers() {
        if (actualWorkers > 0 && PopulationManager.Instance.UnassignWorker())
        {
            actualWorkers--;
        }
    }
    public void ShowProductionUI()
    {
        UIManager.Instance.showProductionStore(this);
    }

    protected override void OnBuildingClicked()
    {
        this.ShowProductionUI();
    }
}
