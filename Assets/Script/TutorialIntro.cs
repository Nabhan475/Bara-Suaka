using System.Collections;
using UnityEngine;

/// <summary>
/// Menampilkan perkenalan MC + tutorial saat Level 1 dimulai.
/// Pasang di objek kosong "TutorialIntro" di scene Level1.
/// </summary>
public class TutorialIntro : MonoBehaviour
{
    [SerializeField] private string characterName = "Damar";
    [SerializeField] private Sprite portrait;

    [TextArea(2, 4)]
    [SerializeField]
    private string[] lines =
    {
        "Halo, aku Damar, pemadam kebakaran hutan. Hutan ini sedang dilalap api dan banyak satwa yang terjebak!",
        "Gunakan tombol A / D atau panah kiri-kanan untuk berjalan, dan SPACE untuk melompat.",
        "Tekan tombol tembak untuk menyemprotkan air. Padamkan api di pohon yang menghalangi jalan.",
        "Hati-hati, api akan mengurangi nyawamu. Dekati satwa yang terjebak lalu tekan tombol Selamatkan.",
        "Capai checkpoint terakhir sambil menyelamatkan semua satwa. Ayo mulai!"
    };

    private IEnumerator Start()
    {
        yield return null; // tunggu 1 frame supaya DialogueUI.Instance sudah siap
        while (LevelIntroVideo.IsShowing) yield return null;
        if (DialogueUI.Instance) DialogueUI.Instance.ShowLines(characterName, portrait, lines);
    }
}