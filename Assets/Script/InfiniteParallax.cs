using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
[DefaultExecutionOrder(100)]
public class InfiniteParallax : MonoBehaviour
{
    [Header("Camera")]
    public Transform cameraTransform;

    [Header("Parallax Settings")]
    [Range(-1f, 2f)]
    public float parallaxFactor = 0.5f;

    private Camera mainCamera;
    private SpriteRenderer originalRenderer;

    private List<Transform> tiles = new List<Transform>();

    private float tileWidth;
    private Vector3 previousCameraPosition;

    void Start()
    {
        originalRenderer = GetComponent<SpriteRenderer>();

        if (cameraTransform == null)
        {
            cameraTransform = Camera.main.transform;
        }

        mainCamera = cameraTransform.GetComponent<Camera>();

        // Pertahankan ukuran sprite yang sudah diatur di Scene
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

        // Tambahkan ruang cadangan di kedua sisi kamera
        int tileCount =
            Mathf.CeilToInt(cameraWidth / tileWidth) + 2;

        float cameraLeft =
            cameraTransform.position.x - cameraWidth / 2f;

        // Sprite pertama
        tiles.Add(transform);

        // Posisi awal semua sprite
        float startX = cameraLeft - tileWidth;

        transform.position = new Vector3(
            startX + tileWidth / 2f,
            transform.position.y,
            transform.position.z
        );

        // Buat salinan dari sprite yang sama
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
            renderer.sharedMaterial =
                originalRenderer.sharedMaterial;

            renderer.sortingLayerID =
                originalRenderer.sortingLayerID;

            renderer.sortingOrder =
                originalRenderer.sortingOrder;

            renderer.flipX = originalRenderer.flipX;
            renderer.flipY = originalRenderer.flipY;

            tiles.Add(copy.transform);
        }
    }

    void LateUpdate()
    {
        Vector3 cameraMovement =
            cameraTransform.position - previousCameraPosition;

        // Pergerakan parallax
        float movement =
            cameraMovement.x * (1f - parallaxFactor);

        foreach (Transform tile in tiles)
        {
            tile.position += Vector3.right * movement;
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

        // Cari tile paling kiri dan kanan
        Transform leftmost = tiles[0];
        Transform rightmost = tiles[0];

        foreach (Transform tile in tiles)
        {
            if (tile.position.x < leftmost.position.x)
                leftmost = tile;

            if (tile.position.x > rightmost.position.x)
                rightmost = tile;
        }

        // Pindahkan tile kiri ke kanan jika sudah keluar kamera
        if (leftmost.position.x + tileWidth / 2f <
            cameraLeft - tileWidth)
        {
            leftmost.position =
                rightmost.position + Vector3.right * tileWidth;
        }

        // Pindahkan tile kanan ke kiri jika sudah keluar kamera
        if (rightmost.position.x - tileWidth / 2f >
            cameraRight + tileWidth)
        {
            rightmost.position =
                leftmost.position - Vector3.right * tileWidth;
        }
    }
}