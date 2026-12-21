
using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Video;
using TMPro;
using System.Collections;

public class MainMenu : MonoBehaviour
{
    [Header("Panel")]
    [SerializeField] private GameObject menuPanel;
    [SerializeField] private GameObject storyPanel;

    [Header("Transisi Panel")]
    [SerializeField] private CanvasGroup panelFade;
    [SerializeField, Min(0.05f)] private float fadeDuration = 0.24f;

    [Header("Video Intro Opsional")]
    [SerializeField] private GameObject introPanel;
    [SerializeField] private VideoPlayer introVideo;
    [SerializeField] private RawImage introImage;

    [Header("Teks Cerita")]
    [SerializeField] private TMP_Text storyText;

    [TextArea(6, 14)]
    [SerializeField] private string story =
        "Hutan yang dulu hijau kini diselimuti api. Kemarau panjang dan api liar " +
        "membuat kebakaran meluas dengan cepat.\n\n" +
        "Kamu adalah seorang pemadam kebakaran hutan. Bawa selang airmu, terjang rintangan, " +
        "dan padamkan api yang menghalangi jalan.\n\n" +
        "MISI:\n" +
        "- Padamkan api yang menghalangi jalan\n" +
        "- Selamatkan semua satwa yang terjebak\n" +
        "- Capai checkpoint terakhir dengan selamat";

    [Header("Animasi Cerita")]
    [SerializeField] private float typingSpeed = 0.04f;

    [SerializeField] private GameObject beginMissionButton;

    [Header("Scene")]
    [SerializeField] private string firstLevelScene = "Level1";

    private Coroutine typingCoroutine;
    private Coroutine introTimeout;
    private bool introActive;
    private Coroutine panelTransition;
    private Action nextPanel;

    private void Start()
    {
        Time.timeScale = 1f;

        storyText.text = "";
        ShowMenu();
    }

    private void ShowMenu()
    {
        CloseIntro();
        menuPanel.SetActive(true);
        storyPanel.SetActive(false);

        if (beginMissionButton != null)
        {
            beginMissionButton.SetActive(false);
        }

        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
            typingCoroutine = null;
        }
    }

    private void OnEnable()
    {
        if (!introVideo) return;

        introVideo.prepareCompleted += OnIntroPrepared;
        introVideo.loopPointReached += OnIntroFinished;
        introVideo.errorReceived += OnIntroError;
    }

    private void OnDisable()
    {
        if (introVideo)
        {
            introVideo.prepareCompleted -= OnIntroPrepared;
            introVideo.loopPointReached -= OnIntroFinished;
            introVideo.errorReceived -= OnIntroError;
        }

        CloseIntro();

        if (panelTransition != null) StopCoroutine(panelTransition);
        panelTransition = null;
        nextPanel = null;
        HidePanelFade();
    }

    // Tombol Start di menu utama
    public void OnStartPressed()
    {
        if (!menuPanel.activeSelf || panelTransition != null) return;

        TransitionTo(OpenIntroOrStory);
    }

    private void OpenIntroOrStory()
    {
        menuPanel.SetActive(false);

        if (!introPanel || !introImage || !LevelIntroVideo.HasSource(introVideo))
        {
            ShowStory();
            return;
        }

        introActive = true;
        introImage.enabled = false;
        introPanel.SetActive(true);
        introTimeout = StartCoroutine(WaitForIntro());
        LevelIntroVideo.PrepareVideo(introVideo);
    }

    public void OnSkipIntroPressed()
    {
        if (introActive) TransitionTo(ShowStory);
    }

    private IEnumerator WaitForIntro()
    {
        yield return new WaitForSecondsRealtime(10f);
        introTimeout = null;
        if (introActive) TransitionTo(ShowStory);
    }

    private void OnIntroPrepared(VideoPlayer source)
    {
        if (!introActive) return;

        var fitter = introImage.GetComponent<AspectRatioFitter>();
        if (fitter && source.width > 0 && source.height > 0)
            fitter.aspectRatio = (float)source.width / source.height;

        source.Play();
    }

    private void LateUpdate()
    {
        if (!introActive || !introVideo.isPrepared) return;

        if (!introImage.enabled && introVideo.texture)
        {
            introImage.texture = introVideo.texture;
            introImage.enabled = true;
        }

        if (introVideo.time > 0) CancelIntroTimeout();
    }

    private void OnIntroFinished(VideoPlayer source)
    {
        if (introActive) TransitionTo(ShowStory);
    }

    private void OnIntroError(VideoPlayer source, string message)
    {
        if (introActive) TransitionTo(ShowStory);
    }

    private void CancelIntroTimeout()
    {
        if (introTimeout == null) return;

        StopCoroutine(introTimeout);
        introTimeout = null;
    }

    private void CloseIntro()
    {
        bool wasActive = introActive;
        introActive = false;
        CancelIntroTimeout();

        if (wasActive && introVideo) introVideo.Stop();
        if (introImage)
        {
            introImage.enabled = false;
            introImage.texture = null;
        }
        if (introPanel && introPanel.activeSelf) introPanel.SetActive(false);
    }

    private void TransitionTo(Action showPanel)
    {
        if (!panelFade)
        {
            showPanel();
            return;
        }

        nextPanel = showPanel;
        if (panelTransition == null)
            panelTransition = StartCoroutine(FadeBetweenPanels());
    }

    private IEnumerator FadeBetweenPanels()
    {
        panelFade.gameObject.SetActive(true);
        panelFade.blocksRaycasts = true;

        while (nextPanel != null)
        {
            yield return FadeOverlayTo(1f);

            while (nextPanel != null)
            {
                Action swap = nextPanel;
                nextPanel = null;
                swap();
            }

            yield return FadeOverlayTo(0f);
        }

        HidePanelFade();
        panelTransition = null;
    }

    private IEnumerator FadeOverlayTo(float target)
    {
        float start = panelFade.alpha;
        float duration = Mathf.Max(0.05f, fadeDuration);
        float elapsed = 0f;
        while (elapsed < duration)
        {
            if (target == 0f && nextPanel != null) yield break;

            elapsed += Mathf.Min(Time.unscaledDeltaTime, duration * 0.25f);
            panelFade.alpha = Mathf.SmoothStep(start, target, elapsed / duration);
            yield return null;
        }

        panelFade.alpha = target;
    }

    private void HidePanelFade()
    {
        if (!panelFade) return;

        panelFade.alpha = 0f;
        panelFade.blocksRaycasts = false;
        panelFade.gameObject.SetActive(false);
    }

    private void ShowStory()
    {
        CloseIntro();
        storyPanel.SetActive(true);

        // Sembunyikan tombol Mulai Misi
        if (beginMissionButton != null)
        {
            beginMissionButton.SetActive(false);
        }

        // Kosongkan teks sebelum animasi dimulai
        storyText.text = "";

        // Mulai animasi mengetik
        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
        }

        typingCoroutine = StartCoroutine(TypeStory());
    }

    // Coroutine animasi mengetik
    private IEnumerator TypeStory()
    {
        storyText.text = "";

        foreach (char character in story)
        {
            storyText.text += character;

            yield return new WaitForSeconds(typingSpeed);
        }

        // Animasi selesai
        typingCoroutine = null;

        // Tampilkan tombol Mulai Misi
        if (beginMissionButton != null)
        {
            beginMissionButton.SetActive(true);
        }
    }

    // Tombol Mulai Misi
    public void OnBeginMission()
    {
        if (panelTransition == null) SceneManager.LoadScene(firstLevelScene);
    }

    // Tombol Kembali
    public void OnBackPressed()
    {
        if (panelTransition == null && !menuPanel.activeSelf) TransitionTo(ShowMenu);
    }

    // Tombol Exit
    public void OnExitPressed()
    {
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
