using UnityEngine;
using UnityEngine.UI;

public class MusicToggle : MonoBehaviour
{
    [Header("References")]
    public AudioSource audioSource;
    public Button uiButton;      // optional: assign Button itself (will auto-get Image if buttonImage empty)
    public Image buttonImage;    // Image component yang akan diganti sprite-nya

    [Header("Icons")]
    public Sprite playIcon;
    public Sprite pauseIcon;

    [Header("Options")]
    public bool startPlaying = true;

    void Awake()
    {
        // kalau buttonImage belum di-assign, coba ambil dari uiButton
        if (buttonImage == null && uiButton != null)
            buttonImage = uiButton.GetComponent<Image>();

        // kalau uiButton belum di-assign, coba ambil Button di object ini (atau child)
        if (uiButton == null)
            uiButton = GetComponent<Button>();

        // tambahkan listener otomatis agar tidak perlu manual set di Inspector
        if (uiButton != null)
        {
            uiButton.onClick.RemoveListener(TogglePlayPause); // safe
            uiButton.onClick.AddListener(TogglePlayPause);
        }
    }

    void Start()
    {
        if (audioSource == null)
            Debug.LogWarning("MusicToggle: AudioSource belum di-assign.");

        if (buttonImage == null)
            Debug.LogWarning("MusicToggle: buttonImage belum di-assign. Ikon tidak akan berubah.");

        // setup awal state
        if (startPlaying && audioSource != null)
        {
            if (!audioSource.isPlaying)
                audioSource.Play();
        }
        else if (audioSource != null)
        {
            audioSource.Pause();
        }

        UpdateIcon();
    }

    public void TogglePlayPause()
    {
        if (audioSource == null)
        {
            Debug.LogWarning("MusicToggle.TogglePlayPause: audioSource null.");
            return;
        }

        if (audioSource.isPlaying)
        {
            audioSource.Pause();
            Debug.Log("MusicToggle: Pause music.");
        }
        else
        {
            // jika audio sebelumnya di-stop, Play() untuk mulai; jika pause, UnPause() akan melanjutkan.
            if (audioSource.time > 0f)
                audioSource.UnPause();
            else
                audioSource.Play();
            Debug.Log("MusicToggle: Play/UnPause music.");
        }

        UpdateIcon();
    }

    void UpdateIcon()
    {
        if (buttonImage == null)
            return;

        if (audioSource != null && audioSource.isPlaying)
            buttonImage.sprite = pauseIcon;
        else
            buttonImage.sprite = playIcon;
    }
}
