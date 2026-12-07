using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Bar inventory di bawah layar berisi satwa yang sudah diselamatkan.
/// Jumlah slot = jumlah satwa yang harus diselamatkan di level ini.
/// </summary>
public class InventoryUI : MonoBehaviour
{
    public static InventoryUI Instance { get; private set; }

    [Header("Slot (isi dengan Image ikon di dalam tiap slot)")]
    [SerializeField] private Image[] slotIcons;

    [Header("Opsional")]
    [SerializeField] private TMP_Text counterText;   // contoh: "Satwa 1/3"

    public int RescuedCount { get; private set; }
    public int TotalAnimals => slotIcons.Length;
    public bool AllRescued => RescuedCount >= slotIcons.Length;

    private void Awake()
    {
        Instance = this;
        RescuedCount = 0;

        foreach (Image icon in slotIcons)
            icon.enabled = false; // slot kosong di awal

        UpdateCounter();
    }

    public void AddAnimal(Sprite icon)
    {
        if (RescuedCount >= slotIcons.Length) return;

        Image slot = slotIcons[RescuedCount];
        slot.sprite = icon;
        slot.enabled = true;

        RescuedCount++;
        UpdateCounter();
    }

    private void UpdateCounter()
    {
        if (counterText != null)
            counterText.text = "Terselamatkan " + RescuedCount + "/" + slotIcons.Length;
    }
}
