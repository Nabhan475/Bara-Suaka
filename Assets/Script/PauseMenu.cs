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

    private void Start()
    {
        Resume(); // pastikan game tidak dalam keadaan pause saat scene mulai
    }

    private void Update()
    {
        // Tombol ESC sebagai shortcut (butuh Active Input Handling = Old atau Both)
        if (Input.GetKeyDown(KeyCode.Escape) && !PlayerHealth.IsDead)
        {
            if (IsPaused) Resume(); else Pause();
        }
    }

    /// Hubungkan ke tombol "Menu" (ikon pause) di pojok layar
    public void Pause()
    {
        if (PlayerHealth.IsDead) return;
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
