using UnityEngine;
using TMPro;
public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance { get; private set; }

    [Header("Inventory State")]
    public bool HasKey { get; private set; } = false;

    [Header("UI References")]
    [Tooltip("The TextMeshPro text on the top right of the screen.")]
    public TextMeshProUGUI inventoryText;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void Start()
    {
        UpdateInventoryUI();
    }

    public void CollectKey()
    {
        HasKey = true;
        UpdateInventoryUI();
    }

    public void UseKey()
    {
        HasKey = false;
        UpdateInventoryUI();
    }

    void UpdateInventoryUI()
    {
        if (inventoryText != null)
            inventoryText.text = HasKey ? "Key" : "No item";
    }
}