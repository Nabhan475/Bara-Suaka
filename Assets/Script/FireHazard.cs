
using UnityEngine;

/// <summary>
/// Api di pohon. Melukai player jika disentuh,
/// padam jika terkena semprotan air.
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class FireHazard : MonoBehaviour
{
    [Header("Damage")]
    [SerializeField] public float damage = 10f;

    [Header("Pemadaman")]
    [SerializeField] public int hitsToExtinguish = 1;

    [Header("Visual")]
    [SerializeField] public GameObject fireVisual;
    [SerializeField] public GameObject extinguishedVisual;
    [SerializeField] public GameObject smokeEffect;

    public bool IsExtinguished => extinguished;
    private int hits;
    private bool extinguished;
    private Collider2D col;

    private void Awake()
    {
        col = GetComponent<Collider2D>();
        col.isTrigger = true;

        // Kondisi awal
        if (fireVisual != null)
            fireVisual.SetActive(true);

        if (extinguishedVisual != null)
            extinguishedVisual.SetActive(false);

        if (smokeEffect != null)
            smokeEffect.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (extinguished) return;

        DamagePlayer(other);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (extinguished) return;

        DamagePlayer(other);
    }

    private void DamagePlayer(Collider2D other)
    {
        PlayerHealth player = other.GetComponentInParent<PlayerHealth>();

        if (player != null)
            player.TakeDamage(damage);
    }

    public void ApplyWater()
    {
        if (extinguished || !isActiveAndEnabled) return;
        hits++;
        var bar = GetComponentInChildren<TargetHealthBar>();
        if (bar) bar.ShowHealth(hitsToExtinguish - hits, hitsToExtinguish);
        if (hits >= hitsToExtinguish)
            Extinguish();
    }

    private void Extinguish()
    {
        extinguished = true;
        if (InventoryUI.Instance) InventoryUI.Instance.UpdateCounter();

        // Matikan collider api
        col.enabled = false;

        // Matikan animasi pohon terbakar
        if (fireVisual != null)
            fireVisual.SetActive(false);

        // Tampilkan pohon setelah dipadamkan
        if (extinguishedVisual != null)
            extinguishedVisual.SetActive(true);

        // Aktifkan efek asap
        if (smokeEffect != null)
            smokeEffect.SetActive(true);
    }
}
