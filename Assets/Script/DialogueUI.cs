using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Panel teks di bagian bawah layar (ada foto karakter, nama, teks, tombol lanjut).
/// Dipakai untuk tutorial (banyak baris) dan percakapan satwa (1 pesan).
/// PENTING: pasang script ini di Canvas / objek kosong, JANGAN di panel dialognya sendiri,
/// karena panel akan di-SetActive(false).
/// </summary>
public class DialogueUI : MonoBehaviour
{
    public static DialogueUI Instance { get; private set; }

    [Header("Referensi UI")]
    [SerializeField] private GameObject panel;
    [SerializeField] private Image portraitImage;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text bodyText;
    [SerializeField] private Button nextButton;
    [SerializeField] private TMP_Text nextButtonLabel;

    [Header("Pengaturan")]
    [SerializeField] private float typeDelay = 0.03f; // jeda per huruf (0 = langsung tampil)

    private string[] lines;
    private int index;
    private Action onFinished;
    private Coroutine typingRoutine;
    private bool isTyping;
    private bool messageMode;
    public bool IsTyping => isTyping;
    public AnimalRescue MessageOwner { get; private set; }

    private void Awake()
    {
        Instance = this;
        nextButton.onClick.AddListener(OnNextPressed);
        panel.SetActive(false);
    }

    /// Tampilkan beberapa baris teks dengan tombol Lanjut (untuk tutorial).
    public void ShowLines(string speaker, Sprite portrait, string[] dialogueLines, Action finished = null)
    {
        if (dialogueLines == null || dialogueLines.Length == 0) return;

        messageMode = false;
        MessageOwner = null;
        lines = dialogueLines;
        index = 0;
        onFinished = finished;

        Open(speaker, portrait);
        nextButton.gameObject.SetActive(true);
        ShowCurrentLine();
    }

    /// Tampilkan satu pesan tanpa tombol Lanjut (untuk satwa).
    public void ShowMessage(string speaker, Sprite portrait, string text, AnimalRescue owner = null)
    {
        messageMode = true;
        MessageOwner = owner;
        lines = new[] { text };
        index = 0;
        onFinished = null;

        Open(speaker, portrait);
        nextButton.gameObject.SetActive(false);
        ShowCurrentLine();
    }

    /// Sembunyikan panel HANYA jika sedang menampilkan pesan satwa (tutorial tidak ikut tertutup).
    public void HideMessage()
    {
        if (messageMode) Hide();
    }

    public void Hide()
    {
        if (typingRoutine != null) StopCoroutine(typingRoutine);
        isTyping = false;
        messageMode = false;
        MessageOwner = null;
        panel.SetActive(false);
    }

    private void Open(string speaker, Sprite portrait)
    {
        nameText.text = speaker;
        portraitImage.sprite = portrait;
        portraitImage.enabled = portrait != null;
        panel.SetActive(true);
    }

    private void ShowCurrentLine()
    {
        if (typingRoutine != null) StopCoroutine(typingRoutine);

        if (nextButtonLabel != null)
            nextButtonLabel.text = (index >= lines.Length - 1) ? "Mengerti" : "Lanjut";

        typingRoutine = StartCoroutine(TypeLine(lines[index]));
    }

    private IEnumerator TypeLine(string line)
    {
        isTyping = true;
        bodyText.text = "";
        foreach (char c in line)
        {
            bodyText.text += c;
            if (typeDelay > 0f) yield return new WaitForSecondsRealtime(typeDelay);
        }
        isTyping = false;
    }

    private void OnNextPressed()
    {
        // Klik saat teks masih mengetik -> langsung tampilkan semua
        if (isTyping)
        {
            if (typingRoutine != null) StopCoroutine(typingRoutine);
            bodyText.text = lines[index];
            isTyping = false;
            return;
        }

        index++;
        if (index >= lines.Length)
        {
            Action callback = onFinished;
            Hide();
            callback?.Invoke();
        }
        else
        {
            ShowCurrentLine();
        }
    }
}
