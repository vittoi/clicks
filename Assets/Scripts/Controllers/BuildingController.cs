using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class BuildingController : MonoBehaviour, IClickable
{
    [SerializeField] private Renderer _constructionRenderer;
    [SerializeField] private GameObject _completedVisual;

    [HideInInspector]public ConstructionData data;
    private float _constructionProgress;
    protected bool _isConstructed;
    public bool ConsumeClick => true;

    public virtual void activate() {}
    protected abstract void OnBuildingClicked();

    public void StartConstruction(ConstructionData data)
    {
        this.data = data;
        _isConstructed = false;
        _constructionProgress = 0f;

        // Configura estado inicial
        //_completedVisual.SetActive(true);

        // Inicia coroutine
        StartCoroutine(ConstructionRoutine());
    }

    private IEnumerator ConstructionRoutine()
    {
        float timeSpent = 0;
        // Progressão da construção
        while (_constructionProgress < 1f)
        {
            timeSpent += Time.deltaTime;
            if ((int)timeSpent%3 == 0) { 
                // Atualiza visual
                UpdateConstructionVisual();
            }
            _constructionProgress = timeSpent / data.buildTime;
            yield return null;
        }

        CompleteConstruction();
    }

    private void UpdateConstructionVisual()
    {
        // Atualiza shader ou modelos progressivos
        //_constructionRenderer.material.SetFloat("_Progress", _constructionProgress);

        // Ou alterna entre modelos de estágios de construção
        //int currentStage = Mathf.FloorToInt(_constructionProgress * data.constructionStages);
        //ShowConstructionStage(currentStage);
    }

    private void CompleteConstruction()
    {
        _isConstructed = true;
        Debug.Log($"{data.name} is completed");
        //_completedVisual.SetActive(true);

        // Ativa funcionalidades
        GetComponent<BuildingController>()?.activate();

        // Notifica manager
        BuildingManager.Instance.OnBuildingCompleted(this);
    }

    public BuildingType GetBuildingType()
    {
        return data.type;
    }


    public void OnClick()
    {
        if (!IsPointerOverUI() && _isConstructed)
        {
            OnBuildingClicked();
        }
    }

    private bool IsPointerOverUI()
    {
        return false; //UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject();
    }
}
