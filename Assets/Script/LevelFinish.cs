using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelFinish : MonoBehaviour
{
    public static LevelFinish instance;

    [Header("Pengaturan UI & Scene")]
    public GameObject panelLevelSelesai;
    public string Level2;

    [SerializeField] private InventoryUI requiredMission;
    [SerializeField] private NextLevelPortal finishPortal;
    private bool sudahSelesai = false;
    public bool IsPortalFinishActive => sudahSelesai && finishPortal;

    private void Awake()
    {
        instance = this;
    }

    public void SelesaikanLevel()
    {
        if (sudahSelesai || (requiredMission && !requiredMission.MissionComplete)) return;

        sudahSelesai = true;
        Time.timeScale = 0f;

        if (finishPortal)
        {
            finishPortal.FlashOnArrival();
            StartCoroutine(ShowPanelAfterFlash());
        }
        else
        {
            panelLevelSelesai.SetActive(true);
        }
    }

    private IEnumerator ShowPanelAfterFlash()
    {
        yield return new WaitForSecondsRealtime(NextLevelPortal.ArrivalDuration);
        panelLevelSelesai.SetActive(true);
    }

    // Hubungkan fungsi ini ke OnClick() pada tombol Next Level
    public void KeLevelSelanjutnya()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(Level2);
    }
}