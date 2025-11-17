using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class UIJumpscareImage : MonoBehaviour
{
    public static UIJumpscareImage Instance;

    [Header("Referensi")]
    public Image  jumpscareImage;
    public float  fadeDuration = 0.2f;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        if (jumpscareImage != null)
        {
            jumpscareImage.gameObject.SetActive(false); // tersembunyi sejak start
            SetAlpha(0f);
        }
    }

    /*────────────────────────────
     *  1) Fade in  › tahan › fade out
     *───────────────────────────*/
    public void Trigger(float tahan = 0.6f)
    {
        if (!IsReady()) return;
        StopAllCoroutines();
        StartCoroutine(TampilkanJumpscare(tahan));
    }

    /*────────────────────────────
     *  2) Instan muncul, auto-hide
     *───────────────────────────*/
    public void TriggerInstant(float tahan = 0.6f)
    {
        if (!IsReady()) return;
        StopAllCoroutines();
        jumpscareImage.gameObject.SetActive(true);
        SetAlpha(1f);
        StartCoroutine(AutoHideAfter(tahan));
    }

    /*────────────────────────────
     *  3) SINKRON gambar-suara-shake
     *───────────────────────────*/
    public void PlayJumpscareWithSound(string sfxName, float tahan = 0.6f, float shakeMag = 0.4f, float shakeDur = 0.3f)
    {
        if (!IsReady()) return;
        StopAllCoroutines();
        StartCoroutine(JumpscareSequence(sfxName, tahan, shakeMag, shakeDur));
    }

    /*==============================================================*/

    IEnumerator JumpscareSequence(string sfx, float tahan, float mag, float dur)
    {
        jumpscareImage.gameObject.SetActive(true);
        SetAlpha(1f);                                   // langsung tampil
        AudioManager.Instance.PlaySFX(sfx);             // suara DI FRAME SAMA
        CameraShake.Instance.Shake(mag, dur);           // shake di frame sama

        yield return new WaitForSeconds(tahan);

        // Fade-out cepat lalu sembunyikan
        yield return FadeTo(0f);
        jumpscareImage.gameObject.SetActive(false);
    }

    IEnumerator TampilkanJumpscare(float tahan)
    {
        jumpscareImage.gameObject.SetActive(true);
        yield return FadeTo(1f);
        yield return new WaitForSeconds(tahan);
        yield return FadeTo(0f);
        jumpscareImage.gameObject.SetActive(false);
    }

    IEnumerator AutoHideAfter(float delay)
    {
        yield return new WaitForSeconds(delay);
        SetAlpha(0f);
        jumpscareImage.gameObject.SetActive(false);
    }

    IEnumerator FadeTo(float target)
    {
        float t = 0f, start = jumpscareImage.color.a;
        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            SetAlpha(Mathf.Lerp(start, target, t / fadeDuration));
            yield return null;
        }
        SetAlpha(target);
    }

    /*────────────────────────────*/
    bool IsReady()
    {
        if (jumpscareImage == null)
        {
            Debug.LogWarning("⚠️ JumpscareImage belum di-assign!");
            return false;
        }
        return true;
    }

    void SetAlpha(float a)
    {
        Color c = jumpscareImage.color;
        c.a = a;
        jumpscareImage.color = c;
    }
}
