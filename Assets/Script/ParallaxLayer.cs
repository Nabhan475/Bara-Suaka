using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ParallaxLayer : MonoBehaviour
{
    [Header("Parallax Settings")]
    public Transform cameraTransform;

    [Range(-1f, 2f)]
    public float parallaxFactor = 0.5f;

    private Vector3 previousCameraPosition;

    void Start()
    {
        if (cameraTransform == null)
        {
            cameraTransform = Camera.main.transform;
        }

        previousCameraPosition = cameraTransform.position;
    }

    void LateUpdate()
    {
        Vector3 cameraMovement =
            cameraTransform.position - previousCameraPosition;

        float parallaxMovement =
            1f - parallaxFactor;

        transform.position += new Vector3(
            cameraMovement.x * parallaxMovement,
            0f,
            0f
        );

        previousCameraPosition = cameraTransform.position;
    }
}