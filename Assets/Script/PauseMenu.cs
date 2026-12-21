using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

/// <summary>
/// Tombol Menu membuka panel pause (Resume / Menu / Restart) dan menghentikan game.
/// Tombol Resume -> Resume(), Tombol Menu Restart -> pakai SceneButtons.
/// Pasang di Canvas.
/// </summary>
public class PauseMenu : MonoBehaviour
{
    public static bool IsPaused { get; private set; }

    [SerializeField] private GameObject pausePanel;

    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject levelCompletePanel;
    [SerializeField] private GameObject[] hudElements;
    [SerializeField] private GameObject menuButton;
    [SerializeField] private GameObject dialoguePanel;
    [SerializeField] private GameObject inventoryBar;
    [SerializeField] private GameObject inventoryCounter;
    [SerializeField] private GameObject hitWarningPanel;

    private void Awake()
    {
        UpdateHudVisibility();
    }

    private void LateUpdate()
    {
        UpdateHudVisibility();
    }

    private void UpdateHudVisibility()
    {
        bool visible = !(pausePanel && pausePanel.activeInHierarchy)
            && !(gameOverPanel && gameOverPanel.activeInHierarchy)
            && !(levelCompletePanel && levelCompletePanel.activeInHierarchy);

        bool dialogueVisible = dialoguePanel && dialoguePanel.activeInHierarchy;
        bool menuVisible = visible && !dialogueVisible;
        if (menuButton && menuButton.activeSelf != menuVisible)
            menuButton.SetActive(menuVisible);

        if (hudElements == null) return;

        bool hideInventory = dialogueVisible || (hitWarningPanel && hitWarningPanel.activeSelf);

        foreach (GameObject element in hudElements)
        {
            if (!element) continue;

            bool inventoryElement = element == inventoryBar || element == inventoryCounter;
            bool elementVisible = visible && !(hideInventory && inventoryElement);
            if (element.activeSelf != elementVisible)
                element.SetActive(elementVisible);
        }
    }

    private void Start()
    {
        Resume(); // pastikan game tidak dalam keadaan pause saat scene mulai
    }

    private void Update()
    {
        if (LevelIntroVideo.IsShowing) return;

        // Tombol ESC sebagai shortcut (butuh Active Input Handling = Old atau Both)
        if (Input.GetKeyDown(KeyCode.Escape) && !PlayerHealth.IsDead)
        {
            if (IsPaused) Resume(); else Pause();
        }
    }

    /// Hubungkan ke tombol "Menu" (ikon pause) di pojok layar
    public void Pause()
    {
        if (PlayerHealth.IsDead || (levelCompletePanel && levelCompletePanel.activeSelf)
            || (LevelFinish.instance && LevelFinish.instance.IsPortalFinishActive)) return;
        pausePanel.SetActive(true);
        Time.timeScale = 0f;
        IsPaused = true;
    }

    /// Hubungkan ke tombol "Resume"
    public void Resume()
    {
        pausePanel.SetActive(false);
        Time.timeScale = 1f;
        IsPaused = false;
    }
}
