using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class DialogManager : MonoBehaviour
{
    [Header("UI Dialog")]
    public GameObject dialogPanel;
    public TextMeshProUGUI dialogText;
    public TextMeshProUGUI personName;

    [Header("Karakter - Aurelian")]
    public Image aurelianImage;
    public Sprite pangeranAurelian;
    public Sprite patahKakiAurelian;
    public Sprite aurelianKucing;
    public CanvasGroup aurelianCanvasGroup;

    [Header("Karakter - Eriath")]
    public Image eriathImage;
    public Sprite eriathDefault;
    public Sprite eriathKaki;
    public Sprite eriathNyihir;

    [Header("Audio")]
    public AudioSource bgmSource;
    public AudioSource sfxSource;
    public AudioClip bgmClip;
    public AudioClip whisperClip;
    public AudioClip screamCrackClip;
    public AudioClip meowClip;
    public AudioClip evilLaughClip;
    public AudioClip jumpscareClip;

    [Header("Isi Dialog")]
    [TextArea(3, 10)]
    public string[] dialogLines;
    private int currentLine;
    private bool isDialogActive = false;

    [Header("Transisi Scene")]
    public string nextSceneName = "Scene2";
    public GameObject fadePanel;

    void Start()
    {
        currentLine = 0;

        if (dialogPanel != null)
            dialogPanel.SetActive(false); // Matikan panel di awal

        if (fadePanel != null)
            fadePanel.SetActive(false); // Matikan transisi fade di awal

        if (bgmSource != null && bgmClip != null)
        {
            bgmSource.clip = bgmClip;
            bgmSource.loop = true;
            bgmSource.Play();
        }

        StartDialog();
    }

    void Update()
    {
        if (isDialogActive && Input.GetKeyDown(KeyCode.Space))
        {
            NextLine();
        }
    }

    public void StartDialog()
    {
        if (dialogLines == null || dialogLines.Length == 0)
        {
            Debug.LogWarning("❗ dialogLines kosong! Harap isi di Inspector.");
            return;
        }

        currentLine = 0;
        isDialogActive = true;

        if (dialogPanel != null)
            dialogPanel.SetActive(true); // ✅ Tambahkan baris ini agar panel muncul

        ShowDialog();
    }

    void ShowDialog()
    {
        if (currentLine < dialogLines.Length)
        {
            string[] parts = dialogLines[currentLine].Split('|');
            if (parts.Length >= 2)
            {
                personName.text = parts[0];
                dialogText.text = parts[1];
            }

            // Ganti sprite karakter berdasarkan line
            if (aurelianImage != null)
            {
                switch (currentLine)
                {
                    case 0: aurelianImage.sprite = pangeranAurelian; break;
                    case 7:
                    case 8:
                    case 9: aurelianImage.sprite = patahKakiAurelian; break;
                    case 15: aurelianImage.sprite = aurelianKucing; break;
                }
            }

            if (eriathImage != null)
            {
                switch (currentLine)
                {
                    case 0:
                    case 1:
                    case 2:
                    case 3: eriathImage.sprite = eriathDefault; break;
                    case 6:
                    case 7:
                    case 8: eriathImage.sprite = eriathKaki; break;
                    case 15:
                    case 17:
                    case 18:
                    case 19: eriathImage.sprite = eriathNyihir; break;
                }
            }

            // SFX berdasarkan line
            switch (currentLine)
            {
                case 6:  sfxSource?.PlayOneShot(whisperClip); break;
                case 7:  sfxSource?.PlayOneShot(screamCrackClip); break;
                case 15: sfxSource?.PlayOneShot(evilLaughClip); break;
                case 16: sfxSource?.PlayOneShot(meowClip); break;
            }
        }
        else
        {
            EndDialog();
        }
    }

    void NextLine()
    {
        currentLine++;
        ShowDialog();
    }

    void EndDialog()
    {
        isDialogActive = false;

        if (dialogText != null) dialogText.text = "";
        if (personName != null) personName.text = "";
        if (dialogPanel != null) dialogPanel.SetActive(false);

        if (sfxSource && jumpscareClip)
            sfxSource.PlayOneShot(jumpscareClip);

        if (eriathImage != null)
            StartCoroutine(ShakeImage(eriathImage, 1.2f, 10f));

        if (aurelianCanvasGroup != null)
            StartCoroutine(FadeCanvasGroup(aurelianCanvasGroup, 1f, 0f, 1.5f));

        StartCoroutine(FadeAndLoadScene());
    }

    IEnumerator FadeCanvasGroup(CanvasGroup cg, float start, float end, float duration)
    {
        float t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            cg.alpha = Mathf.Lerp(start, end, t / duration);
            yield return null;
        }
        cg.alpha = end;
        cg.gameObject.SetActive(false);
    }

    IEnumerator ShakeImage(Image image, float duration, float magnitude)
    {
        Vector3 originalPos = image.rectTransform.anchoredPosition;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            float offsetX = Random.Range(-1f, 1f) * magnitude;
            float offsetY = Random.Range(-1f, 1f) * magnitude;
            image.rectTransform.anchoredPosition = originalPos + new Vector3(offsetX, offsetY, 0f);
            elapsed += Time.deltaTime;
            yield return null;
        }

        image.rectTransform.anchoredPosition = originalPos;
    }

    IEnumerator FadeAndLoadScene()
    {
        if (fadePanel != null)
        {
            fadePanel.SetActive(true);

            CanvasGroup cg = fadePanel.GetComponent<CanvasGroup>();
            if (cg == null)
                cg = fadePanel.AddComponent<CanvasGroup>();

            cg.alpha = 0f;
            cg.interactable = false;
            cg.blocksRaycasts = false;

            float duration = 1.5f;
            float t = 0f;

            while (t < duration)
            {
                t += Time.deltaTime;
                cg.alpha = Mathf.Clamp01(t / duration);
                yield return null;
            }

            yield return new WaitForSeconds(0.5f);
        }

        SceneManager.LoadScene(nextSceneName);
    }
}
