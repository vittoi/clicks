using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    // Singleton para acesso global
    public static UIManager Instance;
    private ConstructionDatabaseSO constructionDB;

    public Vector3 tooltipOffset;

    [Header("Painéis")]
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject constructionMenu;
    [SerializeField] private GameObject quantitySelectionPanel;
    [SerializeField] private GameObject QueuePanel;
    [SerializeField] private GameObject PopulationPanel;
    [SerializeField] private GameObject ProductionPanel;
    [SerializeField] private GameObject PortalPanel;
    [SerializeField] private GameObject ResourcesPanel;
    [SerializeField] private GameObject storageToolTipPanel;
    [SerializeField] private GameObject storagePanel;
    [SerializeField] private GameObject warningPanel;
    [SerializeField] private GameObject selectTypePanel;


    [Header("Selection quantity")]
    [SerializeField] private Slider quantitySlider;
    [SerializeField] private TMP_Text amountText;
    [SerializeField] private TMP_Text maxAmountText;
    [SerializeField] private Button confirmButton;
    [SerializeField] private Button cancelButton;
    [SerializeField] private Button infiniteButton;

    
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
    void Start()
    {
        constructionMenu.SetActive(false);
        mainMenuPanel.SetActive(false);
        quantitySelectionPanel.SetActive(false);
        ProductionPanel.SetActive(false);
        PortalPanel.SetActive(false);
        selectTypePanel.SetActive(false);
        storagePanel.SetActive(false);

        constructionDB = DatabaseLoader.DB.constructionDB;

        EventManager.OnUpdateResourcesUI += UpdateResourceUI;
    }

    private void OnDestroy()
    {
        EventManager.OnUpdateResourcesUI -= UpdateResourceUI;
    }

    public void UpdateResourceUI(ResourceType type)
    {
        ResourcesUI res = ResourcesPanel.GetComponent<ResourcesUI>();
        res.UpdateById(type);

    }

    public void InitializeResources() {
        ResourcesUI res = ResourcesPanel.GetComponent<ResourcesUI>();
        res.Setup();
    }

    public void toggleExpeditionUI() {
        ResourcesUI res = ResourcesPanel.GetComponent<ResourcesUI>();
        res.toogleExpedition();
    }


    public void updatePopulationUI(int actual, int max, int available) {
        PopulationPanel.GetComponent<PopulationUI>().Setup($"{actual}/{max}", available.ToString());

    }
    public void showProductionStore(ProductionBuilding pb) {
        ProductionPanel.SetActive(true);
        ProductionPanel.GetComponent<ProductionUI>().Setup(pb);
        registerPanel(ProductionPanel);
    }
    public void hideProductionStore()
    {
        ProductionPanel.GetComponent<ProductionUI>().clear();
        ProductionPanel.SetActive(false);
        unregisterPanel(ProductionPanel);
    }

    public void showWarning(string text, Action onConfirm, Action onCancel)
    {
        warningPanel.SetActive(true);
        Action wrappedConfirm = () => {
            hideWarning();
            onConfirm?.Invoke();
        };

        Action wrappedCancel = () => {
            hideWarning();
            onCancel?.Invoke();
        };

        warningPanel.GetComponent<WarningUI>().Setup(text, wrappedConfirm, wrappedCancel);
        registerPanel(warningPanel);
    }
    public void hideWarning()
    {
        warningPanel.SetActive(false);
        unregisterPanel(warningPanel);
    }
    public void InsertQueueUI() {

        Queue<Process> fila = ActionQueueManager.Instance.getPlayerQueue();
        QueuePanel.GetComponent<QueueUI>().InsertEntry(fila);
    }

    public void DeleteQueueUI(int index = 0)
    {
        Queue<Process> fila = ActionQueueManager.Instance.getPlayerQueue();
        QueuePanel.GetComponent<QueueUI>().DeleteEntryUI(fila, index);
    }

    private void registerPanel(GameObject go) {
        GameManager.Instance.RegisterPausingPanel(go);
    }

    private void unregisterPanel(GameObject go)
    {
        GameManager.Instance.UnregisterPausingPanel(go);
    }

    public void ConstructionShowTooltip(Transform slot)
    {
        constructionMenu.SetActive(true);
        //constructionMenu.transform.position = tooltipOffset;//TODO mudar depois para posicionar proximo da construcao (constructionPos + )
        constructionMenu.GetComponent<ConstructionTooltip>().Initialize(constructionDB.GetAvailableBuildings(), slot);
        registerPanel(constructionMenu);
    }

    public void ConstructionHideTooltip()
    {
        constructionMenu.SetActive(false);
        unregisterPanel(constructionMenu);
    }

    public void ToggleMainMenu()
    {
        if (!mainMenuPanel.activeSelf)
        {
            ShowMainMenu();
        }
        else
        {
            HideAllPanels();
        }
    }

    public void ShowMainMenu()
    {
        mainMenuPanel.SetActive(true);
        registerPanel(mainMenuPanel);
    }

    public void HideMainMenu()
    {
        mainMenuPanel.SetActive(false);
        unregisterPanel(mainMenuPanel);
    }

    public void HideAllPanels()
    {
        HideMainMenu();
        ConstructionHideTooltip();
        hideProductionStore();
        HideQuantitySelection();
        HidePortalOptionsUI();
        HideStorageUI();
        HideSelectTypeUI();
    }

    public void ShowQuantitySelection(int maxValue, Action<int> onConfirm, Action onCancel)
    {
        quantitySelectionPanel.SetActive(true);
        quantitySlider.minValue = 1;
        quantitySlider.maxValue = (int)maxValue;
        maxAmountText.text = maxValue.ToString();

        quantitySlider.value = 1;

        UpdateAmountText(1);

        // Configurar os callbacks dos botões
        confirmButton.onClick.AddListener(() => {
            onConfirm?.Invoke((int)quantitySlider.value);
            HideQuantitySelection();
        });

        cancelButton.onClick.AddListener(() => {
            onCancel?.Invoke();
            HideQuantitySelection();
        });

        infiniteButton.onClick.AddListener(() => {
            onConfirm(-1);
            HideQuantitySelection();
        });
        quantitySlider.onValueChanged.AddListener(UpdateAmountText);

        StartCoroutine(HandleMouseScroll());
        registerPanel(quantitySelectionPanel);
    }
    private IEnumerator HandleMouseScroll()
    {
        Slider quantitySlider = quantitySelectionPanel.transform.GetChild(0).GetComponent<Slider>();
        while (quantitySelectionPanel.activeSelf)
        {
            float scroll = Input.mouseScrollDelta.y;
            if (scroll != 0)
            {
                float newValue = quantitySlider.value + (scroll > 0 ? 1 : -1);
                quantitySlider.value = Mathf.Clamp(newValue, 1, quantitySlider.maxValue);
            }
            yield return null;
        }
    }
    private void UpdateAmountText(float value)
    {
        amountText.text = ((int)value).ToString();

        // Destaque visual se estiver no mínimo/máximo
        if (value == 1) amountText.color = Color.yellow;
        else if (value == quantitySlider.maxValue) amountText.color = Color.green;
        else amountText.color = Color.black;
    }

    public void HideQuantitySelection()
    {
        quantitySelectionPanel.SetActive(false);
        quantitySlider.onValueChanged.RemoveAllListeners();
        confirmButton.onClick.RemoveAllListeners();
        cancelButton.onClick.RemoveAllListeners();
        infiniteButton.onClick.RemoveAllListeners();
        unregisterPanel(quantitySelectionPanel);
    }

    public void showPortalOptionsUI()
    {
        PortalPanel.SetActive(true);
        PortalPanel.GetComponent<PortalUI>().Setup();
        registerPanel(PortalPanel);
    }

    public void HidePortalOptionsUI()
    {
        PortalPanel.SetActive(false);
        unregisterPanel(PortalPanel);
    }

    public void showStorageUI(ProductionBuilding pb)
    {
        storagePanel.SetActive(true);
        storagePanel.GetComponent<StorageUI>().Setup(pb);
        registerPanel(storagePanel);
    }
    public void HideStorageUI()
    {
        storagePanel.SetActive(false);
        unregisterPanel(storagePanel);
    }
    public void ShowStorageToolTip(string name, ResourceType type, int amount, int capacity)
    {
        //get mouse position, transform to screen point
        Vector3 mousePos = toolTipPosition(storageToolTipPanel);

        storageToolTipPanel.SetActive(true);
        storageToolTipPanel.transform.position = mousePos;
        storageToolTipPanel.GetComponent<storageToolTipUI>().Setup(name, type, amount, capacity);
    }

    private Vector3 toolTipPosition(GameObject panel) {
        Vector3 mousePos = Input.mousePosition;

        // 2. Ajustar para garantir que o tooltip não saia da tela
        float tooltipWidth = panel.GetComponent<RectTransform>().rect.width;
        float tooltipHeight = panel.GetComponent<RectTransform>().rect.height;

        // Se o tooltip ultrapassar a borda direita
        if (mousePos.x + tooltipWidth > Screen.width)
        {
            mousePos.x = Screen.width - tooltipWidth;
        }

        // Se o tooltip ultrapassar a borda superior
        if (mousePos.y + tooltipHeight > Screen.height)
        {
            mousePos.y = Screen.height - tooltipHeight;
        }

        // 3. Adicionar offset para aparecer acima do cursor
        mousePos.y += 20f; //
        return mousePos;
    }
    public void hideStorageToolTip()
    {
        storageToolTipPanel.SetActive(false);
    }

    public void ShowExcedentTransferUI(int execedentAmount, Action onCancel)
    {
        showWarning($"Você perderá {execedentAmount} dessa construção", null, onCancel);
    }

    public void showSelectTypeUI(StorageController storage)
    {
        selectTypePanel.SetActive(true);
        selectTypePanel.GetComponent<StorageTypeSelectorUI>().Setup(storage, null);
        registerPanel(selectTypePanel);
    }
    public void HideSelectTypeUI()
    {
        selectTypePanel.SetActive(false);
        unregisterPanel(selectTypePanel);
    }
}
