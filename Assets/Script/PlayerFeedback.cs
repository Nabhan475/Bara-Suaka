using UnityEngine;

[RequireComponent(typeof(PlayerMovement), typeof(PlayerHealth))]
public sealed class PlayerFeedback : MonoBehaviour
{
    [SerializeField] private AudioSource effects;
    [SerializeField] private AudioClip spraySound;
    [SerializeField] private AudioClip hitSound;
    [SerializeField] private GameObject firstHitWarning;
    [SerializeField, Min(0.1f)] private float warningDuration = 3.2f;

    private PlayerMovement movement;
    private PlayerHealth health;
    private bool warningShown;
    private float hideWarningAt;

    private void Awake()
    {
        movement = GetComponent<PlayerMovement>();
        health = GetComponent<PlayerHealth>();
        if (firstHitWarning) firstHitWarning.SetActive(false);
    }

    private void OnEnable()
    {
        movement.WaterSprayed += PlaySpray;
        health.Damaged += OnHit;
    }

    private void OnDisable()
    {
        if (movement) movement.WaterSprayed -= PlaySpray;
        if (health) health.Damaged -= OnHit;
        if (firstHitWarning) firstHitWarning.SetActive(false);
    }

    private void Update()
    {
        if (firstHitWarning && firstHitWarning.activeSelf && Time.time >= hideWarningAt)
            firstHitWarning.SetActive(false);
    }

    private void PlaySpray()
    {
        if (effects && spraySound) effects.PlayOneShot(spraySound);
    }

    private void OnHit()
    {
        if (effects && hitSound) effects.PlayOneShot(hitSound);
        if (warningShown || !firstHitWarning) return;

        warningShown = true;
        hideWarningAt = Time.time + warningDuration;
        firstHitWarning.SetActive(true);
    }
}
