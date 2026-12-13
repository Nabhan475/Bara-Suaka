
using UnityEngine;

/// <summary>
/// Api di pohon. Melukai player jika disentuh,
/// padam jika terkena peluru air.
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class FireHazard : MonoBehaviour
{
    [Header("Damage")]
    [SerializeField] public float damage = 10f;

    [Header("Pemadaman")]
    [SerializeField] public int hitsToExtinguish = 1;
    [SerializeField] public string bulletTag = "WaterBullet";

    [Header("Visual")]
    [SerializeField] public GameObject fireVisual;
    [SerializeField] public GameObject extinguishedVisual;
    [SerializeField] public GameObject smokeEffect;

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

        if (other.CompareTag(bulletTag))
        {
            Destroy(other.gameObject);

            hits++;

            if (hits >= hitsToExtinguish)
                Extinguish();

            return;
        }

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

    private void Extinguish()
    {
        extinguished = true;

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
