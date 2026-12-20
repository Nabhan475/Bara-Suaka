
using UnityEngine;

[DefaultExecutionOrder(-100)]
public class CameraFollow : MonoBehaviour
{
    [Header("Target")]
    public Transform player;

    [Header("Camera Settings")]
    [Tooltip("Gunakan posisi kamera di Scene untuk menentukan offset awal terhadap pemain.")]
    [SerializeField] private bool useInitialCameraPosition;
    public float smoothSpeed = 5f;
    public Vector3 offset = new Vector3(0f, 0f, -10f);

    [Header("Movement Settings")]
    public bool followX = true;
    public bool followY = true;

    [SerializeField] private float damageShakeStrength;
    private const float ShakeDuration = 0.18f;
    private PlayerHealth playerHealth;
    private float shakeEnds;
    private Vector3 shakeOffset;
    private Vector3 currentVelocity;

    private void Awake()
    {
        if (useInitialCameraPosition && player != null)
        {
            offset = transform.position - player.position;
            offset.z = transform.position.z;
        }
    }

    private void OnEnable()
    {
        if (damageShakeStrength <= 0f || !player) return;

        playerHealth = player.GetComponentInParent<PlayerHealth>();
        if (playerHealth) playerHealth.Damaged += Shake;
    }

    private void OnDisable()
    {
        if (playerHealth) playerHealth.Damaged -= Shake;
        transform.position -= shakeOffset;
        shakeOffset = Vector3.zero;
        shakeEnds = 0f;
    }

    private void Shake()
    {
        shakeEnds = Time.unscaledTime + ShakeDuration;
    }

    void LateUpdate()
    {
        if (player == null)
            return;

        Vector3 cameraPosition = transform.position - shakeOffset;
        Vector3 targetPosition = player.position + offset;

        // Mengunci sumbu yang tidak ingin diikuti
        if (!followX)
            targetPosition.x = cameraPosition.x;

        if (!followY)
            targetPosition.y = cameraPosition.y;

        // Mempertahankan posisi Z kamera
        targetPosition.z = offset.z;

        // Pergerakan kamera yang lebih halus
        Vector3 followPosition = Vector3.SmoothDamp(
            cameraPosition,
            targetPosition,
            ref currentVelocity,
            1f / smoothSpeed
        );

        float remaining = Mathf.Clamp01((shakeEnds - Time.unscaledTime) / ShakeDuration);
        float phase = (1f - remaining) * 24f;
        shakeOffset = new Vector3(Mathf.Sin(phase), Mathf.Sin(phase * 1.4f), 0f)
            * (remaining * damageShakeStrength);
        transform.position = followPosition + shakeOffset;
    }
}
