using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.Video;

[DefaultExecutionOrder(100)]
public sealed class LevelIntroVideo : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private VideoPlayer video;
    [SerializeField] private RawImage picture;
    [SerializeField] private AudioSource videoAudio;

    private static LevelIntroVideo current;
    public static bool IsShowing => current != null;

    private EventSystem temporaryEventSystem;
    private bool showing;
    private bool previousAudioPause;
    private float prepareDeadline;

    public static bool HasSource(VideoPlayer player)
    {
        if (!player) return false;
        return player.source == VideoSource.Url ? !string.IsNullOrEmpty(player.url) : player.clip != null;
    }

    public static void PrepareVideo(VideoPlayer player)
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        // WebGLVideoBuild menyertakan MP4 terpisah di dalam paket itch.io.
        if (!player.url.Contains("://"))
            player.url = Application.streamingAssetsPath + "/" + player.url;
#endif
        player.Prepare();
    }

    private void Awake()
    {
        if (!panel || !picture || !HasSource(video)) return;

        current = this;
        showing = true;
        previousAudioPause = AudioListener.pause;
        Time.timeScale = 0f;
    }

    private void Start()
    {
        if (!showing) return;

        Time.timeScale = 0f;
        AudioListener.pause = true;
        if (!EventSystem.current)
        {
            var events = new GameObject("EventSystem Intro Sementara");
            events.transform.SetParent(transform, false);
            temporaryEventSystem = events.AddComponent<EventSystem>();
            events.AddComponent<StandaloneInputModule>();
        }

        panel.SetActive(true);
        if (videoAudio && video.audioOutputMode != VideoAudioOutputMode.Direct)
        {
            videoAudio.ignoreListenerPause = true;
            video.audioOutputMode = VideoAudioOutputMode.AudioSource;
            video.controlledAudioTrackCount = 1;
            video.SetTargetAudioSource(0, videoAudio);
        }

        video.prepareCompleted += OnPrepared;
        video.loopPointReached += OnEnded;
        video.errorReceived += OnError;
        prepareDeadline = Time.realtimeSinceStartup + 10f;
        PrepareVideo(video);
    }

    private void OnPrepared(VideoPlayer source)
    {
        if (!showing) return;

        var fitter = picture.GetComponent<AspectRatioFitter>();
        if (fitter && source.width > 0 && source.height > 0)
            fitter.aspectRatio = (float)source.width / source.height;

        source.Play();
    }

    private void Update()
    {
        if (!showing) return;

        if (!picture.enabled && video.texture)
        {
            picture.texture = video.texture;
            picture.enabled = true;
        }

        if (video.time > 0) prepareDeadline = float.PositiveInfinity;
        if (prepareDeadline > 0f && Time.realtimeSinceStartup >= prepareDeadline)
            Finish();
    }

    public void SkipIntro() => Finish();

    private void OnEnded(VideoPlayer source) => Finish();

    private void OnError(VideoPlayer source, string message) => Finish();

    private void OnDisable() => Finish();

    private void Finish()
    {
        if (!showing) return;

        showing = false;
        if (video)
        {
            video.prepareCompleted -= OnPrepared;
            video.loopPointReached -= OnEnded;
            video.errorReceived -= OnError;
            video.Stop();
        }

        if (picture)
        {
            picture.texture = null;
            picture.enabled = false;
        }
        if (panel) panel.SetActive(false);
        if (temporaryEventSystem) Destroy(temporaryEventSystem.gameObject);

        if (current == this)
        {
            current = null;
            AudioListener.pause = previousAudioPause;
            Time.timeScale = 1f;
        }
    }
}
