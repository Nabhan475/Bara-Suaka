
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

public class MainMenu : MonoBehaviour
{
    [Header("Panel")]
    [SerializeField] private GameObject menuPanel;
    [SerializeField] private GameObject storyPanel;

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

    private void Start()
    {
        Time.timeScale = 1f;

        storyText.text = "";
        ShowMenu();
    }

    private void ShowMenu()
    {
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

    // Tombol Start di menu utama
    public void OnStartPressed()
    {
        menuPanel.SetActive(false);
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
        SceneManager.LoadScene(firstLevelScene);
    }

    // Tombol Kembali
    public void OnBackPressed()
    {
        ShowMenu();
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
