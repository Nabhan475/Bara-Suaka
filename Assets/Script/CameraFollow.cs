
using UnityEngine;

[DefaultExecutionOrder(-100)]
public class CameraFollow : MonoBehaviour
{
    [Header("Target")]
    public Transform player;

    [Header("Camera Settings")]
    public float smoothSpeed = 5f;
    public Vector3 offset = new Vector3(0f, 0f, -10f);

    [Header("Movement Settings")]
    public bool followX = true;
    public bool followY = true;

    private Vector3 currentVelocity;

    void LateUpdate()
    {
        if (player == null)
            return;

        Vector3 targetPosition = player.position + offset;

        // Mengunci sumbu yang tidak ingin diikuti
        if (!followX)
            targetPosition.x = transform.position.x;

        if (!followY)
            targetPosition.y = transform.position.y;

        // Mempertahankan posisi Z kamera
        targetPosition.z = offset.z;

        // Pergerakan kamera yang lebih halus
        transform.position = Vector3.SmoothDamp(
            transform.position,
            targetPosition,
            ref currentVelocity,
            1f / smoothSpeed
        );
    }
}
