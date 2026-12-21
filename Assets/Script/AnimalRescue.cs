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
    [SerializeField, Min(1f)] private float readingTime = 3.5f;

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

        DialogueUI.Instance.ShowMessage(animalName, portrait, helpMessage, this);
        rescueButtonObject.SetActive(true);
        if (voice && helpSound && !voice.isPlaying) voice.PlayOneShot(helpSound);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (rescued || other.GetComponentInParent<PlayerHealth>() == null) return;

        if (DialogueUI.Instance.MessageOwner == this) DialogueUI.Instance.HideMessage();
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
        DialogueUI.Instance.ShowMessage(animalName, portrait, thanksMessage, this);
        InventoryUI.Instance.AddAnimal(inventoryIcon);

        StartCoroutine(FinishRescue());
    }

    private IEnumerator FinishRescue()
    {
        var dialogue = DialogueUI.Instance;
        while (dialogue && dialogue.MessageOwner == this && dialogue.IsTyping)
            yield return null;
        if (dialogue && dialogue.MessageOwner == this)
            yield return new WaitForSeconds(readingTime);
        if (dialogue && dialogue.MessageOwner == this) dialogue.HideMessage();
        gameObject.SetActive(false); // satwa "pergi" dengan selamat
    }
}
