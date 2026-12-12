using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Camera))]
public class CameraAspectRatio : MonoBehaviour
{
    private Camera cam;
    private const float TARGET_ASPECT = 16f / 9f;

    void Awake()
    {
        cam = GetComponent<Camera>();
        ApplyAspectRatio();
    }

    void Update()
    {
        ApplyAspectRatio();
    }

    void ApplyAspectRatio()
    {
        float windowAspect =
            (float)Screen.width / Screen.height;

        float scaleHeight = windowAspect / TARGET_ASPECT;

        if (scaleHeight < 1f)
        {
            cam.rect = new Rect(
                0f,
                (1f - scaleHeight) / 2f,
                1f,
                scaleHeight
            );
        }
        else
        {
            float scaleWidth = 1f / scaleHeight;

            cam.rect = new Rect(
                (1f - scaleWidth) / 2f,
                0f,
                scaleWidth,
                1f
            );
        }
    }
}
