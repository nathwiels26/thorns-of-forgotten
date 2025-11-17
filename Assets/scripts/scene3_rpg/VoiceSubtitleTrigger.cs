using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

[RequireComponent(typeof(BoxCollider2D))]
public class VoiceSubtitleTrigger : MonoBehaviour
{
    /* ---------- SETUP ---------- */
    [Header("Setup")]
    [SerializeField] private GameObject subtitlePanel;
    [SerializeField] private TextMeshProUGUI subtitleText;
    [SerializeField] private AudioSource voiceSource;
    [TextArea] [SerializeField] private string[] subtitles;
    [SerializeField] private AudioClip[] clips;

    /* ---------- SFX & GRAPHIC ---------- */
    [Header("SFX & Graphic Jumpscare")]
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioClip   jumpscareClip;
    [SerializeField] private GameObject  jumpscareGraphic;
    [SerializeField] private CanvasGroup graphicCanvasGroup;
    [SerializeField] private float graphicDuration   = 4.5f;
    [SerializeField] private float graphicFadeOutTime = 0.6f;

    /* ---------- BEHAVIOUR ---------- */
    [Header("Behaviour")]
    [SerializeField] private float extraDelay   = 0.1f;
    [SerializeField] private float fadeDuration = 0.25f;
    [SerializeField] private bool  lockPlayerWhileTalking = true;

    /* ---------- VOLUME ---------- */
    [Header("Volume Settings (semua baris)")]
    [SerializeField] private float closeVolume      = 1.2f; // dipakai untuk index 0-8
    [SerializeField] private float jumpscareVolume  = 1.4f; // volume SFX
    [SerializeField] private int   jumpscareIndex   = 8;

    /* ---------- NEXT SCENE ---------- */
    [Header("Next Scene")]
    [SerializeField] private string nextSceneName;

    private bool hasTriggered;
    private PlayerController cachedController;

    /* ---------- INITIALISASI ---------- */
    private void Awake()
    {
        if (subtitlePanel) subtitlePanel.SetActive(false);
        if (jumpscareGraphic) jumpscareGraphic.SetActive(false);
        if (!graphicCanvasGroup && jumpscareGraphic)
            graphicCanvasGroup = jumpscareGraphic.GetComponent<CanvasGroup>();

        if (lockPlayerWhileTalking)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p) cachedController = p.GetComponent<PlayerController>();
        }
    }

    /* ---------- TRIGGER ---------- */
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasTriggered || !other.CompareTag("Player")) return;
        hasTriggered = true;

        if (lockPlayerWhileTalking && cachedController)
            cachedController.enabled = false;

        StartCoroutine(PlaySequence());
    }

    /* ---------- SEQUENCE ---------- */
    private IEnumerator PlaySequence()
    {
        subtitlePanel?.SetActive(true);

        for (int i = 0; i < clips.Length && i < subtitles.Length; i++)
        {
            subtitleText.text = subtitles[i];

            /* Semua baris: gunakan closeVolume */
            float targetVol = closeVolume;

            yield return StartCoroutine(FadeAudio(voiceSource, clips[i], 0f, targetVol, fadeDuration));

            float hold = clips[i].length - fadeDuration;
            if (hold > 0f) yield return new WaitForSeconds(hold);

            yield return StartCoroutine(FadeAudio(voiceSource, null, targetVol, 0f, fadeDuration));

            /* ---------- JUMPSCARE ---------- */
            if (i == jumpscareIndex)
            {
                if (jumpscareGraphic) jumpscareGraphic.SetActive(true);
                if (graphicCanvasGroup) graphicCanvasGroup.alpha = 1f;

                if (jumpscareClip && sfxSource)
                    sfxSource.PlayOneShot(jumpscareClip, jumpscareVolume);

                yield return new WaitForSeconds(graphicDuration);

                IEnumerator fadeGraphic = FadeCanvasGroup(graphicCanvasGroup, 1f, 0f, graphicFadeOutTime);
                IEnumerator fadeSfx     = FadeAudio(sfxSource, null, jumpscareVolume, 0f, graphicFadeOutTime);
                StartCoroutine(fadeGraphic);
                yield return StartCoroutine(fadeSfx);

                if (jumpscareGraphic) jumpscareGraphic.SetActive(false);
            }

            yield return new WaitForSeconds(extraDelay);
        }

        subtitleText.text = "";
        subtitlePanel?.SetActive(false);

        if (lockPlayerWhileTalking && cachedController)
            cachedController.enabled = true;

        if (!string.IsNullOrEmpty(nextSceneName))
            SceneManager.LoadScene(nextSceneName);
    }

    /* ---------- HELPER: FADE AUDIO ---------- */
    private IEnumerator FadeAudio(AudioSource src, AudioClip nextClip,
                                  float from, float to, float duration)
    {
        if (!src) yield break;
        if (nextClip) src.clip = nextClip;

        float t = 0f;
        src.Stop();
        src.volume = from;
        src.Play();

        while (t < duration)
        {
            t += Time.deltaTime;
            src.volume = Mathf.Lerp(from, to, t / duration);
            yield return null;
        }

        src.volume = to;
        if (to == 0f) src.Stop();
    }

    /* ---------- HELPER: FADE CANVASGROUP ---------- */
    private IEnumerator FadeCanvasGroup(CanvasGroup cg, float from, float to, float duration)
    {
        if (!cg) yield break;

        float t = 0f;
        cg.alpha = from;

        while (t < duration)
        {
            t += Time.deltaTime;
            cg.alpha = Mathf.Lerp(from, to, t / duration);
            yield return null;
        }

        cg.alpha = to;
    }

    /* ---------- VALIDATE ---------- */
    private void OnValidate()
    {
        if (clips != null && subtitles != null && clips.Length != subtitles.Length)
            Debug.LogWarning($"[VoiceSubtitleTrigger] clips ({clips.Length}) ≠ subtitles ({subtitles.Length})", this);

        if (jumpscareClip == null)
            Debug.LogWarning("[VoiceSubtitleTrigger] JumpscareClip belum di-assign", this);
        if (jumpscareGraphic == null)
            Debug.LogWarning("[VoiceSubtitleTrigger] JumpscareGraphic belum di-assign", this);
    }
}




