using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ResourcesUI : MonoBehaviour
{

    [SerializeField] private GameObject globalPanel;
    [SerializeField] private GameObject playerPanel;
    [SerializeField] private GameObject cityPanel;
    [SerializeField] private Button next;
    [SerializeField] private Button previous;
    private bool isGlobal;

    private GlobalResourcesUI global;
    private PlayerResourcesUI player;
    private CityResourcesUI city;

    private void Awake()
    {

        next.onClick.AddListener(tooglePanel);
        previous.onClick.AddListener(tooglePanel);
    }
    public void Setup() {
        global = globalPanel.GetComponent<GlobalResourcesUI>();
        player = playerPanel.GetComponent<PlayerResourcesUI>();
        city = cityPanel.GetComponent<CityResourcesUI>();

        Initialize();
        toogleExpedition();
    }

    public void UpdateById(ResourceType type)
    {
        if (ExpeditionManager.Instance.getOnExpedition())
        {
            if (isGlobal)
            {
                global.updateUI(type);
            }
            else
            {
                player.updateUI(type);
            }
        }
        else{
            city.updateUI(type);
        }
    }
    public void Initialize()
    {
        global.updateAllUI();
        player.updateAllUI();
        city.updateAllUI();

    }

    private void tooglePanel()
    {
        globalPanel.SetActive(!isGlobal);
        playerPanel.SetActive(isGlobal);
        if (isGlobal)
        {
            player.updateAllUI();
        }
        else
        {
            global.updateAllUI();
        }
        isGlobal = !isGlobal;
    }

    public void toogleExpedition() {
        if (ExpeditionManager.Instance.getOnExpedition())
        {
            globalPanel.SetActive(true);
            playerPanel.SetActive(false);
            cityPanel.SetActive(false);

            next.gameObject.SetActive(true);
            previous.gameObject.SetActive(true);
            isGlobal = true;
        }
        else
        {
            globalPanel.SetActive(false);
            playerPanel.SetActive(false);
            cityPanel.SetActive(true);

            next.gameObject.SetActive(false);
            previous.gameObject.SetActive(false);
        }
    }
}
