using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(SpriteRenderer))]
[DefaultExecutionOrder(100)]
public class InfiniteParallax : MonoBehaviour
{
    [Header("Camera")]
    public Transform cameraTransform;

    [Header("Parallax Settings")]
    [Range(-1f, 2f)]
    public float parallaxFactor = 0.5f;
    [SerializeField] private bool followCameraY;

    [Header("Flip Settings")]
    public bool alternateFlipX = true;

    private Camera mainCamera;
    private SpriteRenderer originalRenderer;

    private List<Transform> tiles = new List<Transform>();

    private float tileWidth;
    private Vector3 previousCameraPosition;

    void Start()
    {
        originalRenderer = GetComponent<SpriteRenderer>();

        if (cameraTransform == null)
            cameraTransform = Camera.main.transform;

        mainCamera = cameraTransform.GetComponent<Camera>();

        tileWidth = originalRenderer.bounds.size.x;

        if (tileWidth <= 0)
        {
            Debug.LogError("Ukuran sprite tidak valid!");
            enabled = false;
            return;
        }

        previousCameraPosition = cameraTransform.position;

        CreateTiles();
    }

    void CreateTiles()
    {
        float cameraWidth =
            mainCamera.orthographicSize * 2f * mainCamera.aspect;

        int tileCount =
            Mathf.CeilToInt(cameraWidth / tileWidth) + 2;

        float cameraLeft =
            cameraTransform.position.x - cameraWidth / 2f;

        tiles.Add(transform);

        float startX = cameraLeft - tileWidth;

        transform.position = new Vector3(
            startX + tileWidth / 2f,
            transform.position.y,
            transform.position.z
        );

        for (int i = 1; i < tileCount; i++)
        {
            GameObject copy = new GameObject(
                gameObject.name + "_Tile_" + i
            );

            copy.transform.position =
                transform.position + Vector3.right * tileWidth * i;

            copy.transform.rotation = transform.rotation;
            copy.transform.localScale = transform.localScale;

            SpriteRenderer renderer =
                copy.AddComponent<SpriteRenderer>();

            renderer.sprite = originalRenderer.sprite;
            renderer.color = originalRenderer.color;
            renderer.sharedMaterial = originalRenderer.sharedMaterial;
            renderer.sortingLayerID = originalRenderer.sortingLayerID;
            renderer.sortingOrder = originalRenderer.sortingOrder;

            // Flip bergantian
            renderer.flipX = alternateFlipX && (i % 2 == 1)
                ? !originalRenderer.flipX
                : originalRenderer.flipX;

            renderer.flipY = originalRenderer.flipY;

            tiles.Add(copy.transform);
        }
    }

    void LateUpdate()
    {
        Vector3 cameraMovement =
            cameraTransform.position - previousCameraPosition;

        float movement =
            cameraMovement.x * (1f - parallaxFactor);

        foreach (Transform tile in tiles)
        {
            tile.position += new Vector3(movement, followCameraY ? cameraMovement.y : 0f, 0f);
        }

        UpdateTiles();

        previousCameraPosition = cameraTransform.position;
    }

    void UpdateTiles()
    {
        float cameraWidth =
            mainCamera.orthographicSize * 2f * mainCamera.aspect;

        float cameraLeft =
            cameraTransform.position.x - cameraWidth / 2f;

        float cameraRight =
            cameraTransform.position.x + cameraWidth / 2f;

        Transform leftmost = tiles[0];
        Transform rightmost = tiles[0];

        foreach (Transform tile in tiles)
        {
            if (tile.position.x < leftmost.position.x)
                leftmost = tile;

            if (tile.position.x > rightmost.position.x)
                rightmost = tile;
        }

        // Recycling dari kiri ke kanan
        if (leftmost.position.x + tileWidth / 2f <
            cameraLeft - tileWidth)
        {
            leftmost.position =
                rightmost.position + Vector3.right * tileWidth;

            SetAlternateFlip(leftmost, rightmost);
        }

        // Recycling dari kanan ke kiri
        if (rightmost.position.x - tileWidth / 2f >
            cameraRight + tileWidth)
        {
            rightmost.position =
                leftmost.position - Vector3.right * tileWidth;

            SetAlternateFlip(rightmost, leftmost);
        }
    }

    void SetAlternateFlip(Transform tile, Transform neighbor)
    {
        if (!alternateFlipX)
            return;

        SpriteRenderer renderer =
            tile.GetComponent<SpriteRenderer>();

        SpriteRenderer neighborRenderer =
            neighbor.GetComponent<SpriteRenderer>();

        if (renderer != null && neighborRenderer != null)
        {
            renderer.flipX = !neighborRenderer.flipX;
        }
    }
}
