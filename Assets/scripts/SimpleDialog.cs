using UnityEngine;
using TMPro;
using System.Collections;

public class SimpleDialog : MonoBehaviour
{
    [System.Serializable]
    public class DialogLine
    {
        public string speaker;
        [TextArea(2, 4)] public string content;
        public AudioClip voice;
        public GameObject illustrationObject;
    }

    [Header("Dialog Data")]
    public DialogLine[] lines;

    [Header("UI References")]
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI dialogText;
    [Tooltip("Drag parent panel/dialog box agar hilang di akhir.")]
    public GameObject dialogUIPanel;

    [Header("Audio Sources")]
    public AudioSource voiceSource;
    public AudioSource bgmSource;

    [Header("BGM Settings")]
    public AudioClip bgmClip;
    public bool loopBgm = true;
    [Range(0f, 1f)] public float bgmVolume = 0.5f;
    public float bgmFadeInSeconds = 2f;

    [Header("Ending Fade")]
    public SceneEndingManager endingManager;

    private int currentLine = 0;
    private GameObject lastIllustration = null;

    /*──────────────────────────────*/
    void Start()
    {
        Debug.Log("[SimpleDialog] Start dialog.");
        StartCoroutine(FadeInBgm(bgmVolume, bgmFadeInSeconds));
        ShowLine();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
            NextLine();

        /* ====== TEMPORARY TEST KEY ====== */
        if (Input.GetKeyDown(KeyCode.F))
        {
            Debug.Log("[TEST] Tombol F ditekan – langsung memanggil StartFadeOut()");
            if (endingManager != null)
                endingManager.StartFadeOut();
            else
                Debug.LogWarning("[TEST] endingManager belum di-assign!");
        }
        /* ================================= */
    }

    IEnumerator FadeInBgm(float targetVol, float dur)
    {
        if (bgmSource == null || bgmClip == null)
        {
            Debug.LogWarning("[SimpleDialog] BGM Source/Clip belum di-assign.");
            yield break;
        }

        bgmSource.clip   = bgmClip;
        bgmSource.volume = 0f;
        bgmSource.loop   = loopBgm;
        bgmSource.Play();

        float t = 0f;
        while (t < dur)
        {
            t += Time.deltaTime;
            bgmSource.volume = Mathf.Lerp(0f, targetVol, t / dur);
            yield return null;
        }
        bgmSource.volume = targetVol;
        Debug.Log("[SimpleDialog] BGM fade-in selesai.");
    }

    /*───────── Dialog Handling ─────────*/
    void ShowLine()
    {
        if (currentLine >= lines.Length)
        {
            Debug.Log("[SimpleDialog] Tidak ada dialog lagi.");
            return;
        }

        var line = lines[currentLine];
        Debug.Log($"[SimpleDialog] Show line {currentLine + 1}/{lines.Length}: {line.speaker}");

        nameText.text   = line.speaker;
        dialogText.text = line.content;

        if (line.voice != null && voiceSource != null)
        {
            voiceSource.Stop();
            voiceSource.clip = line.voice;
            voiceSource.Play();
        }

        if (lastIllustration != null)
            lastIllustration.SetActive(false);

        if (line.illustrationObject != null)
        {
            line.illustrationObject.SetActive(true);
            lastIllustration = line.illustrationObject;
        }
        else
            lastIllustration = null;
    }

    void NextLine()
    {
        currentLine++;

        if (currentLine < lines.Length)
        {
            ShowLine();
        }
        else
        {
            Debug.Log("[SimpleDialog] Dialog selesai, memulai ending.");

            dialogText.text = "";
            nameText.text   = "";

            if (voiceSource != null)
                voiceSource.Stop();

            if (lastIllustration != null)
                lastIllustration.SetActive(false);

            if (dialogUIPanel != null)
            {
                dialogUIPanel.SetActive(false);
                Debug.Log("[SimpleDialog] Dialog UI panel dinonaktifkan.");
            }
            else
                Debug.LogWarning("[SimpleDialog] dialogUIPanel belum di-assign!");

            if (endingManager != null)
                endingManager.StartFadeOut();
            else
                Debug.LogWarning("[SimpleDialog] EndingManager belum di-assign!");
        }
    }
}
