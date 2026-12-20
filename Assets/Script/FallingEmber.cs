using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class FallingEmber : MonoBehaviour
{
    public FireHazard source;
    private Rigidbody2D body;
    private Vector2 start;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        start = body.position;
    }

    private void FixedUpdate()
    {
        if (source && source.IsExtinguished)
        {
            gameObject.SetActive(false);
            return;
        }

        if (body.position.y <= start.y - 4f)
            body.position = start;
        else
            body.MovePosition(body.position + Vector2.down * 2.5f * Time.fixedDeltaTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        var player = other.GetComponentInParent<PlayerHealth>();
        if (player) player.TakeDamage(10f);
    }
}
