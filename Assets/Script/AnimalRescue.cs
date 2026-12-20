using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Satwa terjebak. Saat player mendekat: muncul teks percakapan + tombol "Selamatkan".
/// Saat tombol diklik: satwa selamat dan masuk ke inventory.
/// Pasang di objek satwa (butuh Collider2D dengan Is Trigger dicentang, ukurannya jangkauan interaksi).
/// </summary>
public class AnimalRescue : MonoBehaviour
{
    [Header("Data Satwa")]
    [SerializeField] private string animalName = "Rusa";
    [SerializeField] private Sprite portrait;         // foto di panel teks
    [SerializeField] private Sprite inventoryIcon;    // ikon di bar inventory

    [TextArea(2, 4)]
    [SerializeField] private string helpMessage = "Tolong aku! Aku terjebak di sini. Tolong selamatkan aku!";
    [TextArea(1, 3)]
    [SerializeField] private string thanksMessage = "Terima kasih, pemadam! Kamu menyelamatkan nyawaku!";

    [Header("Tombol Selamatkan (World Space Canvas di atas satwa)")]
    [SerializeField] private GameObject rescueButtonObject;
    [SerializeField] private Button rescueButton;

    [Header("Suara opsional")]
    [SerializeField] private AudioSource voice;
    [SerializeField] private AudioClip helpSound;
    [SerializeField] private AudioClip rescuedSound;

    private bool rescued;

    private void Awake()
    {
        rescueButtonObject.SetActive(false);
        rescueButton.onClick.AddListener(Rescue);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (rescued || other.GetComponentInParent<PlayerHealth>() == null) return;

        DialogueUI.Instance.ShowMessage(animalName, portrait, helpMessage);
        rescueButtonObject.SetActive(true);
        if (voice && helpSound && !voice.isPlaying) voice.PlayOneShot(helpSound);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (rescued || other.GetComponentInParent<PlayerHealth>() == null) return;

        DialogueUI.Instance.HideMessage();
        rescueButtonObject.SetActive(false);
    }

    private void Rescue()
    {
        if (rescued) return;
        rescued = true;
        if (voice && rescuedSound)
        {
            voice.Stop();
            voice.PlayOneShot(rescuedSound);
        }

        rescueButtonObject.SetActive(false);
        InventoryUI.Instance.AddAnimal(inventoryIcon);
        DialogueUI.Instance.ShowMessage(animalName, portrait, thanksMessage);

        StartCoroutine(FinishRescue());
    }

    private IEnumerator FinishRescue()
    {
        yield return new WaitForSeconds(2f);
        DialogueUI.Instance.HideMessage();
        gameObject.SetActive(false); // satwa "pergi" dengan selamat
    }
}
