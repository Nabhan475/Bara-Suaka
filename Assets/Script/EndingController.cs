using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public sealed class EndingController : MonoBehaviour
{
    [Tooltip("Jika kosong, gunakan klip di Pemutar Outro.")]
    [SerializeField] private VideoClip videoOutro;

    [Tooltip("Satu nama per baris. Jika kosong, gunakan teks di Nama Anggota.")]
    [SerializeField, TextArea(5, 16)] private string anggotaTim;

    [SerializeField, Min(1f)] private float kecepatanKredit = 55f;

    [Header("Referensi scene")]
    [SerializeField] private VideoPlayer pemutar;
    [SerializeField] private GameObject panelKredit;
    [SerializeField] private TMP_Text daftarNama;

    private IEnumerator Start()
    {
        Time.timeScale = 1f;
        if (!string.IsNullOrWhiteSpace(anggotaTim))
            daftarNama.text = anggotaTim.Trim();

        if (pemutar && (videoOutro || LevelIntroVideo.HasSource(pemutar)))
        {
            panelKredit.SetActive(false);
            // LevelIntroVideo membaca clip saat prefab pemutar diaktifkan.
            if (videoOutro) pemutar.clip = videoOutro;
            pemutar.gameObject.SetActive(true);
            while (LevelIntroVideo.IsShowing)
                yield return null;
        }

        panelKredit.SetActive(true);
        yield return GulirKredit();
    }

    private IEnumerator GulirKredit()
    {
        var content = daftarNama.rectTransform;
        var scroll = daftarNama.GetComponentInParent<ScrollRect>();
        if (!scroll || scroll.content != content || !scroll.viewport) yield break;

        // ScrollRect biasanya membatasi posisi teks agar tidak keluar dari viewport.
        scroll.enabled = false;
        Canvas.ForceUpdateCanvases();
        float tinggi = scroll.viewport.rect.height;
        float akhir = Mathf.Max(0f, content.rect.height - tinggi);
        float durasi = (tinggi + akhir) / kecepatanKredit;
        float x = content.anchoredPosition.x;

        for (float waktu = 0; waktu < durasi; waktu += Time.unscaledDeltaTime)
        {
            float progres = Mathf.Sin(waktu / durasi * Mathf.PI * 0.5f);
            content.anchoredPosition = new Vector2(x, Mathf.Lerp(-tinggi, akhir, progres));
            yield return null;
        }

        content.anchoredPosition = new Vector2(x, akhir);
        scroll.enabled = true;
    }
}
