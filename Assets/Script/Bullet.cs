using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 10f;
    public float lifeTime = 3f;

    private float direction;

    public void SetDirection(float dir)
    {
        direction = dir;

        if (direction < 0)
        {
            GetComponent<SpriteRenderer>().flipX = true;
        }
    }

    void Update()
    {
        transform.Translate(Vector2.right * direction * speed * Time.deltaTime);
    }

    void Start()
    {
        Destroy(gameObject, lifeTime);
    }
}
