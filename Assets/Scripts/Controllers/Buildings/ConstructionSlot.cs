using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(Outline))]
public class ConstructionSlot : MonoBehaviour, IClickable
{
    [Header("Config")]
    public Vector3 tooltipOffset = new Vector3(0, 1.5f, 0);
    private Outline _outline;
    private bool isSelected;

    public bool ConsumeClick => true;

    void Awake()
    {
        _outline = GetComponent<Outline>();
        _outline.enabled = false;
        _outline.effectColor = Color.green;
        //_outline. = 4f;

    }

    public void OnMouseEnter()
    {
        _outline.enabled = true;
    }
    public void OnMouseExit()
    {
        _outline.enabled = false;
    }
    public void OnClick()
    {

        if (!isSelected && !GameManager.Instance.isPaused() || CityManager.Instance.onCity)
        {
            isSelected = true;
            UIManager.Instance.ConstructionShowTooltip(this.transform);
            EventManager.OnConstructionConcluded += endSlot;
        }
        else if(isSelected && GameManager.Instance.isPaused())
        {
            isSelected = false;
            UIManager.Instance.ConstructionHideTooltip();
        }
        
        
    }
    private void endSlot() {
        EventManager.OnConstructionConcluded -= endSlot;
        Destroy(this.gameObject);
    }

    private void OnEnable()
    {
        GameManager.OnGameResumed += HandleGameResumed;
    }

    private void OnDisable()
    {
        GameManager.OnGameResumed -= HandleGameResumed;
    }

    private void HandleGameResumed()
    {
        if (isSelected)
        {
            isSelected = false;
        }
    }
}
