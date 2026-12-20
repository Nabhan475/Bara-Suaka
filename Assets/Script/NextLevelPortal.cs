using UnityEngine;
using UnityEngine.Rendering.Universal;

[RequireComponent(typeof(SpriteRenderer))]
public class NextLevelPortal : MonoBehaviour
{
    public const float ArrivalDuration = 0.22f;

    [SerializeField] private Sprite[] frames;
    [SerializeField] private Light2D glow;

    private SpriteRenderer portal;
    private float arrivalEnds;

    private void Awake()
    {
        portal = GetComponent<SpriteRenderer>();
    }

    public void FlashOnArrival()
    {
        arrivalEnds = Time.unscaledTime + ArrivalDuration;
    }

    private void Update()
    {
        if (frames.Length == 0) return;

        float flash = Mathf.Clamp01((arrivalEnds - Time.unscaledTime) / ArrivalDuration);
        float clock = flash > 0f ? Time.unscaledTime : Time.time;
        portal.sprite = frames[(int)(clock * 7f) % frames.Length];
        portal.color = Color.Lerp(new Color(.78f, .88f, .89f), Color.white, flash);

        if (glow)
            glow.intensity = .27f + .08f * Mathf.Sin(clock * 4f) + flash * .85f;
    }
}