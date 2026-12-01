using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelFinish : MonoBehaviour
{
    public static LevelFinish instance;

    [Header("Pengaturan UI & Scene")]
    public GameObject panelLevelSelesai;
    public string Level2;

    private bool sudahSelesai = false;

    private void Awake()
    {
        instance = this;
    }

    public void SelesaikanLevel()
    {
        if (sudahSelesai) return;

        sudahSelesai = true;
        panelLevelSelesai.SetActive(true);
        Time.timeScale = 0f;
    }

    // Hubungkan fungsi ini ke OnClick() pada tombol Next Level
    public void KeLevelSelanjutnya()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(Level2);
    }
}