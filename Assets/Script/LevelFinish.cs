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
    [SerializeField] private MafiaBoss requiredBoss;
    [SerializeField] private NextLevelPortal finishPortal;
    [SerializeField] private TMPro.TMP_Text missionHint;
    [SerializeField] private GameObject missionHintPanel;
    private Coroutine hintRoutine;
    private bool sudahSelesai = false;
    public bool IsPortalFinishActive => sudahSelesai && finishPortal;

    private void OnEnable()
    {
        instance = this;
        // Jika mafia kalah lebih dulu, cek kembali saat misi terakhir selesai.
        if (requiredBoss && requiredMission) requiredMission.MissionCompleted += SelesaikanLevel;
    }

    private void OnDisable()
    {
        if (requiredMission) requiredMission.MissionCompleted -= SelesaikanLevel;
        if (instance == this) instance = null;
    }

    public void SelesaikanLevel()
    {
        if (sudahSelesai || (requiredBoss && !requiredBoss.IsDefeated)) return;
        if (requiredMission && !requiredMission.MissionComplete)
        {
            if (missionHint && missionHintPanel)
            {
                if (hintRoutine != null) StopCoroutine(hintRoutine);
                string hint = requiredBoss ? "Mafia kalah! Tuntaskan misi yang tersisa." : "Tuntaskan misi untuk membuka portal.";
                missionHint.text = hint + "\nSatwa " + requiredMission.RescuedCount
                    + "/" + requiredMission.TotalAnimals + "   Api " + requiredMission.ExtinguishedCount
                    + "/" + requiredMission.TotalFires;
                missionHintPanel.SetActive(true);
                hintRoutine = StartCoroutine(HideMissionHint());
            }

            return;
        }

        if (missionHintPanel) missionHintPanel.SetActive(false);

        sudahSelesai = true;
        StartCoroutine(ShowCompletion());
    }

    private IEnumerator ShowCompletion()
    {
        // Biarkan pesan satwa terakhir terbaca sebelum waktu dibekukan.
        while (requiredBoss && DialogueUI.Instance && DialogueUI.Instance.MessageOwner)
            yield return null;
        Time.timeScale = 0f;

        if (finishPortal)
        {
            finishPortal.FlashOnArrival();
            yield return new WaitForSecondsRealtime(NextLevelPortal.ArrivalDuration);
        }
        panelLevelSelesai.SetActive(true);
    }

    private IEnumerator HideMissionHint()
    {
        yield return new WaitForSecondsRealtime(3.5f);
        missionHintPanel.SetActive(false);
        hintRoutine = null;
    }

    // Hubungkan fungsi ini ke OnClick() pada tombol Next Level
    public void KeLevelSelanjutnya()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(Level2);
    }
}
