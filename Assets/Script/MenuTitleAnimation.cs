using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasGroup))]
public class MenuTitleAnimation : MonoBehaviour
{
    [SerializeField] private RawImage[] flames;
    [SerializeField] private float fadeDuration = 1f;
    [SerializeField] private float framesPerSecond = 9f;
    [SerializeField] private float bobHeight = 17f;

    private const int FrameCount = 6;
    private CanvasGroup title;
    private RectTransform titleRect;
    private Canvas canvas;
    private Vector2 restPosition;
    private Vector3 restScale;
    private Quaternion restRotation;
    private float elapsed;
    private float mouseLean;

    private void Awake()
    {
        title = GetComponent<CanvasGroup>();
        titleRect = (RectTransform)transform;
        canvas = GetComponentInParent<Canvas>();
        restPosition = titleRect.anchoredPosition;
        restScale = titleRect.localScale;
        restRotation = titleRect.localRotation;
    }

    private void OnEnable()
    {
        elapsed = 0f;
        mouseLean = 0f;
        UpdateAppearance();
    }

    private void Update()
    {
        elapsed += Time.unscaledDeltaTime;
        float targetLean = 0f;
        if (Input.mousePresent && canvas)
        {
            Camera uiCamera = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
                titleRect, Input.mousePosition, uiCamera, out Vector2 cursor)
                && titleRect.rect.Contains(cursor))
            {
                targetLean = Mathf.Clamp(cursor.x / (titleRect.rect.width * .5f), -1f, 1f);
            }
        }

        mouseLean = Mathf.Lerp(mouseLean, targetLean, 1f - Mathf.Exp(-5f * Time.unscaledDeltaTime));
        UpdateAppearance();
    }

    private void UpdateAppearance()
    {
        title.alpha = fadeDuration > 0f
            ? Mathf.SmoothStep(0f, 1f, elapsed / fadeDuration)
            : 1f;

        float sway = Mathf.Sin(elapsed * 1.9f);
        titleRect.anchoredPosition = restPosition + new Vector2(mouseLean * 11f, sway * bobHeight);
        titleRect.localRotation = restRotation * Quaternion.Euler(0f, 0f, sway * .7f - mouseLean * 2.4f);
        float scale = Mathf.Lerp(.95f, 1f, title.alpha) + .022f * Mathf.Sin(elapsed * 2.1f);
        titleRect.localScale = new Vector3(restScale.x * scale, restScale.y * scale, restScale.z);

        if (flames == null) return;
        for (int i = 0; i < flames.Length; i++)
        {
            if (!flames[i]) continue;

            int frame = ((int)(elapsed * (framesPerSecond + i * .32f)) + i * 2) % FrameCount;
            flames[i].uvRect = new Rect((float)frame / FrameCount, 0f, 1f / FrameCount, 1f);
        }
    }
}
