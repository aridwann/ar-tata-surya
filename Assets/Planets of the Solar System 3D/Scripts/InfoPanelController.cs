using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class InfoPanelController : MonoBehaviour
{
    [Header("References")]
    public GameObject infoPanel;    // panel yang berisi info (UI)
    public Button overlayButton;    // full-screen transparent button untuk klik di luar
    public Button toggleButton;     // tombol yang memanggil Toggle() (opsional)

    [Header("Animation (optional)")]
    public CanvasGroup panelCanvasGroup; // optional, untuk fade
    public float fadeDuration = 0.15f;

    bool isOpen = false;
    Coroutine currentFade;

    void Awake()
    {
        // safety checks
        if (infoPanel == null)
            Debug.LogError("InfoPanelController: infoPanel belum di-assign.");
        if (overlayButton != null)
            overlayButton.onClick.AddListener(Hide);
        if (toggleButton != null)
            toggleButton.onClick.AddListener(Toggle);

        // ensure panel starts hidden
        infoPanel.SetActive(false);
        if (panelCanvasGroup != null)
        {
            panelCanvasGroup.alpha = 0f;
            panelCanvasGroup.interactable = false;
            panelCanvasGroup.blocksRaycasts = false;
        }
    }

    public void Toggle()
    {
        if (isOpen) Hide();
        else Show();
    }

    public void Show()
    {
        if (isOpen) return;
        isOpen = true;

        infoPanel.SetActive(true);

        // aktifkan overlay jika tersedia
        if (overlayButton != null)
            overlayButton.gameObject.SetActive(true);

        // fade in jika CanvasGroup diset
        if (panelCanvasGroup != null)
        {
            if (currentFade != null) StopCoroutine(currentFade);
            currentFade = StartCoroutine(FadeCanvasGroup(panelCanvasGroup, panelCanvasGroup.alpha, 1f, fadeDuration, true));
        }
    }

    public void Hide()
    {
        if (!isOpen) return;
        isOpen = false;

        // disable overlay segera (atau bisa tunggu fade)
        if (overlayButton != null)
            overlayButton.gameObject.SetActive(false);

        if (panelCanvasGroup != null)
        {
            if (currentFade != null) StopCoroutine(currentFade);
            currentFade = StartCoroutine(FadeCanvasGroup(panelCanvasGroup, panelCanvasGroup.alpha, 0f, fadeDuration, false));
        }
        else
        {
            infoPanel.SetActive(false);
        }
    }

    IEnumerator FadeCanvasGroup(CanvasGroup cg, float from, float to, float duration, bool makeInteractableAfter)
    {
        float t = 0f;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            cg.alpha = Mathf.Lerp(from, to, Mathf.Clamp01(t / duration));
            yield return null;
        }
        cg.alpha = to;
        cg.interactable = makeInteractableAfter && (to > 0.5f);
        cg.blocksRaycasts = makeInteractableAfter && (to > 0.5f);

        if (to <= 0.01f)
            infoPanel.SetActive(false);

        currentFade = null;
    }
}
