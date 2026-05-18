using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

public class StorageController : ProductionBuilding
{
    private Inventory cityStorage;
    private ResourceType type;
    private int cityCapacity = 100;

    public void InitializeStorage(ResourceType type) { 
        this.type = type;

        cityStorage = new Inventory($"storage{this.GetInstanceID()}",type, cityCapacity);
        ResourceManager.Instance.IncreaseCityMaxCapacity(type, cityCapacity);
    }

    public void changeType(ResourceType newType) {
        bool isCanceled = false;
        int actualAmount = cityStorage.GetResourceAmount(type);

        if (actualAmount > 0)
        {
            //Emite alerta que se continuar perde excedente
            int cityAmount = ResourceManager.Instance.GetCityAmount(type);
            int newCapacity = ResourceManager.Instance.GetCityCapacity(type)  - cityCapacity;
            if (cityAmount > newCapacity)
            {
                UIManager.Instance.ShowExcedentTransferUI(
                    (cityAmount - newCapacity),
                    onCancel: () =>
                    {
                        isCanceled = true;
                    });
            }            
        }
        if (!isCanceled)
        {
            ResourceManager.Instance.IncreaseCityMaxCapacity(type, -1 * cityCapacity);
            type = newType;
            InitializeStorage(type);
        }
    }

    private void OnMouseEnter()
    {
        if(_isConstructed)
            UIManager.Instance.ShowStorageToolTip(name, type, cityStorage.GetResourceAmount(type), cityCapacity);
    }

    private void OnMouseExit()
    {
        UIManager.Instance.hideStorageToolTip();
    }

    public int getCapacity() { 
        return cityCapacity;
    }

    public ResourceType getType()
    {
        return type;
    }
    protected override void OnBuildingClicked()
    {
        UIManager.Instance.showStorageUI(this);
    }

    public Inventory getInv() {
        return cityStorage;
    }
}
