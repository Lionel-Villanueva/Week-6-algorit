using UnityEngine;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    private MyStack<WindowData> windowStack = new();

    [Header("Configuracion de Ventanas")]
    public WindowData inventoryWindow;
    public WindowData statsWindow;
    public WindowData configWindow;
    public WindowData mapWindow;

    [Header("Scriptable Objects")]
    public WindowDataSO inventorySO;
    public WindowDataSO statsSO;
    public WindowDataSO configSO;
    public WindowDataSO mapSO;

    [Header("UI Textos")]
    public TextMeshProUGUI inventoryText;
    public TextMeshProUGUI statsText;
    public TextMeshProUGUI configText;
    public TextMeshProUGUI mapText;

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            CloseLastWindow();
        }
    }

    public void OpenInventory()
    {
        OpenWindow(inventoryWindow);
        UpdateInventoryUI();
    }

    public void OpenStats()
    {
        OpenWindow(statsWindow);
        UpdateStatsUI();
    }

    public void OpenConfig()
    {
        OpenWindow(configWindow);
        UpdateConfigUI();
    }

    public void OpenMap()
    {
        OpenWindow(mapWindow);
        UpdateMapUI();
    }

    void OpenWindow(WindowData data)
    {
        if (data.WindowObject != null)
        {
            data.WindowObject.SetActive(true);
            windowStack.Push(data);
            Debug.Log("Ventana abierta: " + data.WindowName);
        }
    }

    [Button]
    public void CloseLastWindow()
    {
        if (windowStack.Count == 0) return;

        WindowData lastWindow = windowStack.Pop();
        lastWindow.WindowObject.SetActive(false);
    }

    [Button]
    public void IncreaseInventory()
    {
        inventorySO.value += 10;
        UpdateInventoryUI();
    }

    [Button]
    public void IncreaseStats()
    {
        statsSO.value += 5;
        UpdateStatsUI();
    }

    [Button]
    public void IncreaseConfig()
    {
        configSO.value += 1;
        UpdateConfigUI();
    }

    [Button]
    public void IncreaseMap()
    {
        mapSO.value += 1;
        UpdateMapUI();
    }

    private void UpdateInventoryUI()
    {
        if (inventoryText != null)
            inventoryText.text = inventorySO.windowName + " Valor: " + inventorySO.value;
    }

    private void UpdateStatsUI()
    {
        if (statsText != null)
            statsText.text = statsSO.windowName + " Valor: " + statsSO.value;
    }

    private void UpdateConfigUI()
    {
        if (configText != null)
            configText.text = configSO.windowName + " Valor: " + configSO.value;
    }

    private void UpdateMapUI()
    {
        if (mapText != null)
            mapText.text = mapSO.windowName + " Valor: " + mapSO.value;
    }
}