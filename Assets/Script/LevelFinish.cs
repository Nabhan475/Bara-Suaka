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
    [SerializeField] private TMPro.TMP_Text missionHint;
    [SerializeField] private GameObject missionHintPanel;
    private Coroutine hintRoutine;
    private bool sudahSelesai = false;
    public bool IsPortalFinishActive => sudahSelesai && finishPortal;

    private void Awake()
    {
        instance = this;
    }

    public void SelesaikanLevel()
    {
        if (sudahSelesai) return;
        if (requiredMission && !requiredMission.MissionComplete)
        {
            if (missionHint && missionHintPanel)
            {
                if (hintRoutine != null) StopCoroutine(hintRoutine);
                missionHint.text = "Tuntaskan misi untuk membuka portal.\nSatwa " + requiredMission.RescuedCount
                    + "/" + requiredMission.TotalAnimals + "   Api " + requiredMission.ExtinguishedCount
                    + "/" + requiredMission.TotalFires;
                missionHintPanel.SetActive(true);
                hintRoutine = StartCoroutine(HideMissionHint());
            }

            return;
        }

        if (missionHintPanel) missionHintPanel.SetActive(false);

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

    private IEnumerator HideMissionHint()
    {
        yield return new WaitForSecondsRealtime(3.5f);
        missionHintPanel.SetActive(false);
        hintRoutine = null;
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