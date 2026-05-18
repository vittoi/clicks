using System.Collections;
using System.Collections.Generic;
using TMPro;
using System;
using UnityEngine;
using UnityEngine.AI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public List<ResourceType> types;
    public List<Material> materiais;
    public Vector3 posicaoInicial;

    private HashSet<GameObject> pausingPanels = new HashSet<GameObject>();
    private bool isSystemPaused = false;
    private GameObject player;


    public static event Action OnGamePaused;
    public static event Action OnGameResumed;


    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // Opcional: persistir entre cenas
        }
        else
        {
            Destroy(gameObject);
        }
        

    }

    private void Start()
    {
        for (int i = 0; i < types.Count; i++)
        {
            ResourceTypeExtensions.insertMaterials(types[i], materiais[i]);
        }
    }


    public void RegisterPausingPanel(GameObject panel)
    {
        pausingPanels.Add(panel);
        UpdatePauseState();
    }

    public void UnregisterPausingPanel(GameObject panel)
    {
        if (pausingPanels.Contains(panel))
        {
            pausingPanels.Remove(panel);
            UpdatePauseState();
        }
    }

    public void ToggleSystemPause(bool isCutScene = false)
    {
        isSystemPaused = !isSystemPaused;
        if(!isCutScene)
            UpdatePauseState();

        if (isSystemPaused && pausingPanels.Count == 0)
        {
            if (!isCutScene)
            {
                UIManager.Instance.ShowMainMenu();
            }
            OnGamePaused?.Invoke();
        }
        else
        {
            isSystemPaused = false;
            UIManager.Instance.HideAllPanels();
            OnGameResumed?.Invoke();
        }
    }

    private void UpdatePauseState()
    {
        bool shouldPause = isSystemPaused || pausingPanels.Count > 0;
        Time.timeScale = shouldPause ? 0 : 1;
        Debug.Log($"Game {(shouldPause ? "Paused" : "Resumed")}");
    }

    public bool isPaused() {
        return isSystemPaused || pausingPanels.Count > 0;
    }

    public void returnPlayerToInit()
    {
        player.GetComponent<NavMeshAgent>().Warp(posicaoInicial);
    }

    public void setPlayer(GameObject player) { 
        this.player = player;
    }

    public Transform getPlayer() { 
        return player.transform;
    }

    public void setPlayerInv(Inventory inv) { 
        player.GetComponent<PlayerController>().setPlayerInv(inv);
    }
}
