using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class HotGround : MonoBehaviour
{
    [SerializeField] private SpriteRenderer flames;
    [SerializeField] private Sprite[] frames;
    [SerializeField] public float damage = 10f;

    private void Update()
    {
        if (flames && frames != null && frames.Length > 0)
            flames.sprite = frames[(int)(Time.time * 8f) % frames.Length];
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        var player = other.GetComponentInParent<PlayerHealth>();
        if (player) player.TakeDamage(damage);
    }
}
