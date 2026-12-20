using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Health bar + 3 nyawa + game over. Pasang di objek Player.
/// Player harus punya tag "Player" dan Rigidbody2D.
/// </summary>
public class PlayerHealth : MonoBehaviour
{
    public static bool IsDead { get; private set; }
    public event System.Action Damaged;

    [Header("Statistik")]
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private int maxLives = 3;
    [SerializeField] private float invulnerableTime = 1f;   // kebal sesaat setelah kena damage
    [SerializeField] private float fallLimitY = -15f;       // jatuh di bawah Y ini = kehilangan 1 nyawa

    [Header("UI")]
    [SerializeField] private Slider healthBar;
    [SerializeField] private Image[] lifeIcons;             // 3 ikon hati / nyawa
    [SerializeField] private Sprite brokenLifeSprite;
    [SerializeField] private GameObject gameOverPanel;

    private float currentHealth;
    private int currentLives;
    private Vector3 startPosition;
    private bool invulnerable;
    private Rigidbody2D rb;
    private SpriteRenderer sr;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponentInChildren<SpriteRenderer>();
    }

    private void Start()
    {
        IsDead = false;
        Time.timeScale = 1f;

        startPosition = transform.position;
        currentHealth = maxHealth;
        currentLives = maxLives;

        if (healthBar != null)
        {
            healthBar.minValue = 0f;
            healthBar.maxValue = maxHealth;
        }
        if (gameOverPanel != null) gameOverPanel.SetActive(false);

        UpdateUI();
    }

    private void Update()
    {
        if (!IsDead && transform.position.y < fallLimitY)
            LoseLife();
    }

    /// Dipanggil oleh api / musuh / jebakan.
    public void TakeDamage(float amount)
    {
        if (IsDead || invulnerable) return;

        currentHealth -= amount;
        if (amount > 0f) Damaged?.Invoke();

        if (currentHealth <= 0f)
        {
            currentHealth = 0f;
            UpdateUI();
            LoseLife();
            return;
        }

        UpdateUI();
        StartCoroutine(InvulnerableRoutine());
    }

    private void LoseLife()
    {
        currentLives--;

        if (currentLives <= 0)
        {
            currentLives = 0;
            UpdateUI();
            Die();
            return;
        }

        // Masih punya nyawa: isi ulang health dan kembali ke titik awal
        currentHealth = maxHealth;
        Respawn();
        UpdateUI();
        StartCoroutine(InvulnerableRoutine());
    }

    public void SetRespawnPoint(Vector3 position)
    {
        startPosition = position;
    }

    private void Respawn()
    {
        transform.position = startPosition;
        if (rb != null)
        {
#if UNITY_6000_0_OR_NEWER
            rb.linearVelocity = Vector2.zero;
#else
            rb.velocity = Vector2.zero;
#endif
        }
    }

    private void Die()
    {
        IsDead = true;
        if (gameOverPanel != null) gameOverPanel.SetActive(true);
        Time.timeScale = 0f; // hentikan game; tombol UI tetap bisa diklik
    }

    private void UpdateUI()
    {
        if (healthBar != null) healthBar.value = currentHealth;

        if (lifeIcons != null)
        {
            for (int i = 0; i < lifeIcons.Length; i++)
            {
                Image icon = lifeIcons[i];
                if (icon == null) continue;

                bool hasLife = i < currentLives;
                icon.overrideSprite = hasLife ? null : brokenLifeSprite;
                icon.enabled = hasLife || brokenLifeSprite != null;
            }
        }
    }

    private IEnumerator InvulnerableRoutine()
    {
        invulnerable = true;
        float timer = 0f;

        while (timer < invulnerableTime)
        {
            if (sr != null) sr.enabled = !sr.enabled; // efek berkedip
            yield return new WaitForSeconds(0.1f);
            timer += 0.1f;
        }

        if (sr != null) sr.enabled = true;
        invulnerable = false;
    }
}
