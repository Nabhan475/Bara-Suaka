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
    public event System.Action MissionCompleted;

    [Header("Slot (isi dengan Image ikon di dalam tiap slot)")]
    [SerializeField] private Image[] slotIcons;

    [Header("Opsional")]
    [SerializeField] private TMP_Text counterText;   // contoh: "Satwa 1/3"

    [SerializeField] private FireHazard[] missionFires = new FireHazard[0];

    public int TotalFires => missionFires.Length;
    public int ExtinguishedCount => System.Array.FindAll(missionFires, fire => fire && fire.IsExtinguished).Length;
    public bool MissionComplete => AllRescued && ExtinguishedCount == missionFires.Length;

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

    public void UpdateCounter()
    {
        if (counterText != null)
        {
            counterText.text = "Satwa " + RescuedCount + "/" + slotIcons.Length;
            if (missionFires.Length > 0)
                counterText.text += "   Api " + ExtinguishedCount + "/" + missionFires.Length;
        }
        if (MissionCompleted != null && MissionComplete) MissionCompleted.Invoke();
    }
}
