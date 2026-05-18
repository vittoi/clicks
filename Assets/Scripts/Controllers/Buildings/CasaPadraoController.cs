using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CasaPadraoController : BuildingController
{
    public override void activate()
    {
        PopulationManager.Instance.increaseMax(data.residentCapacity);
    }

    protected override void OnBuildingClicked()
    {
        Debug.Log("Não implementado ... Ainda ...");
    }

    
}
