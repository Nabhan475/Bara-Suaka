using UnityEngine;

/// <summary>
/// Api di pohon. Melukai player jika disentuh, padam jika terkena peluru air.
/// Pasang di objek pohon-api (collider akan otomatis dijadikan Trigger).
/// Peluru air harus ber-tag "WaterBullet" dan punya Rigidbody2D.
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class FireHazard : MonoBehaviour
{
    [Header("Damage")]
    [SerializeField] public float damage = 10f;

    [Header("Pemadaman")]
    [SerializeField] public int hitsToExtinguish = 1;      // berapa tembakan untuk memadamkan
    [SerializeField] public string bulletTag = "WaterBullet";

    [Header("Visual")]
    [SerializeField] public GameObject fireVisual;          // child berisi sprite/animasi/partikel api
    [SerializeField] public GameObject smokeEffect;         // (opsional) child asap, nonaktif di awal

    private int hits;
    private bool extinguished;
    private Collider2D col;

    private void Awake()
    {
        col = GetComponent<Collider2D>();
        col.isTrigger = true;
        if (smokeEffect != null) smokeEffect.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (extinguished) return;

        if (other.CompareTag(bulletTag))
        {
            Destroy(other.gameObject);
            hits++;
            if (hits >= hitsToExtinguish) Extinguish();
            return;
        }

        DamagePlayer(other);
    }

    // Player yang diam di dalam api tetap terkena damage (jeda diatur oleh invulnerableTime di PlayerHealth)
    private void OnTriggerStay2D(Collider2D other)
    {
        if (extinguished) return;
        DamagePlayer(other);
    }

    private void DamagePlayer(Collider2D other)
    {
        PlayerHealth player = other.GetComponentInParent<PlayerHealth>();
        if (player != null) player.TakeDamage(damage);
    }

    private void Extinguish()
    {
        extinguished = true;
        col.enabled = false;
        if (fireVisual != null) fireVisual.SetActive(false);
        if (smokeEffect != null) smokeEffect.SetActive(true);
    }
}
