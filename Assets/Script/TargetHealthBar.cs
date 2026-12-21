using System.Collections;
using UnityEngine;

/// <summary>Sprite di atas target. Frame pertama penuh, frame terakhir kosong.</summary>
[RequireComponent(typeof(SpriteRenderer))]
public sealed class TargetHealthBar : MonoBehaviour
{
    [SerializeField] private Sprite[] frames;

    public void ShowHealth(int remaining, int maximum)
    {
        if (frames == null || frames.Length < 2 || maximum <= 0) return;

        int last = frames.Length - 1;
        int frame = Mathf.FloorToInt(last * Mathf.Clamp(maximum - remaining, 0, maximum) / (float)maximum);
        GetComponent<SpriteRenderer>().sprite = frames[frame];
        if (remaining <= 0)
        {
            // Mafia langsung dinonaktifkan dan waktu bisa berhenti saat level selesai.
            transform.SetParent(null, true);
            StartCoroutine(HideAfterDefeat());
        }
    }

    private IEnumerator HideAfterDefeat()
    {
        yield return new WaitForSecondsRealtime(0.45f);
        Destroy(gameObject);
    }
}
