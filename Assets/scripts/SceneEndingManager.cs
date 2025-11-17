using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;

public class SceneEndingManager : MonoBehaviour
{
    [Header("Fade Settings")]
    [Tooltip("Drag GameObject panel hitam (harus penuh layar dan punya Image hitam)")]
    public GameObject fadePanelObject;           // drag GameObject, bukan CanvasGroup
    public float      fadeDuration   = 2f;

    [Header("Credit Text")]
    public TextMeshProUGUI creditText;           // drag TMP credit
    public float creditDelay = 1f;               // jeda sebelum credit muncul

    /*──────── internal ────────*/
    private CanvasGroup fadePanel;               // di-set otomatis
    private Image       fadeImage;

    void Awake()
    {
        if (fadePanelObject == null)
        {
            Debug.LogError("[SceneEndingManager] ❌ FadePanelObject belum di-assign!");
            enabled = false;
            return;
        }

        // pastikan punya Image hitam
        fadeImage = fadePanelObject.GetComponent<Image>();
        if (fadeImage == null)
            fadeImage = fadePanelObject.AddComponent<Image>();

        fadeImage.color = Color.black;           // paksa hitam solid

        // pastikan punya CanvasGroup
        fadePanel = fadePanelObject.GetComponent<CanvasGroup>();
        if (fadePanel == null)
            fadePanel = fadePanelObject.AddComponent<CanvasGroup>();

        // tampilkan di hierarchy paling atas (agar menutup segalanya)
        fadePanelObject.transform.SetAsLastSibling();
    }

    void Start()
    {
        fadePanel.alpha = 0f;                    // mulai transparan
        fadePanelObject.SetActive(true);         // pastikan aktif
        if (creditText != null) creditText.alpha = 0f;
    }

    /*──────────────────────────*/
    public void StartFadeOut()
    {
        Debug.Log("[SceneEndingManager] ▶️ Memulai FadeOutSequence");
        StartCoroutine(FadeOutSequence());
    }

    IEnumerator FadeOutSequence()
    {
        /* 1) Fade panel hitam */
        float t = 0f;
        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            fadePanel.alpha = Mathf.Lerp(0f, 1f, t / fadeDuration);
            yield return null;
        }
        fadePanel.alpha = 1f;
        Debug.Log("[SceneEndingManager] ✔️ Layar hitam penuh.");

        /* 2) Tunggu sebelum credit */
        yield return new WaitForSeconds(creditDelay);

        /* 3) Fade-in credit */
        if (creditText != null)
        {
            creditText.transform.SetAsLastSibling();      // pastikan terdepan
            creditText.gameObject.SetActive(true);

            t = 0f;
            const float dur = 2f;
            while (t < dur)
            {
                t += Time.deltaTime;
                creditText.alpha = Mathf.Lerp(0f, 1f, t / dur);
                yield return null;
            }
            creditText.alpha = 1f;
            Debug.Log("[SceneEndingManager] ✔️ Credit tampil penuh.");
        }
        else
        {
            Debug.LogWarning("[SceneEndingManager] ⚠️ CreditText belum di-assign.");
        }
    }
}
