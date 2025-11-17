using System.Collections;
using UnityEngine;
using TMPro;

public class UIInnerVoice : MonoBehaviour
{
    public static UIInnerVoice Instance;

    [Header("Referensi")]
    public TextMeshProUGUI innerText;
    public float fadeDuration = 0.35f;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        SetAlpha(0f);
    }

    /// <summary>
    /// Dipanggil langsung tanpa yield (versi biasa)
    /// </summary>
    public void ShowMonolog(string txt, float hold = 2f)
    {
        StopAllCoroutines(); // Pastikan tidak tumpuk
        StartCoroutine(ShowRoutine(txt, hold));
    }

    /// <summary>
    /// Versi IEnumerator agar bisa dipakai dengan yield return
    /// </summary>
    public IEnumerator ShowMonologYield(string txt, float hold = 2f)
    {
        yield return ShowRoutine(txt, hold);
    }

    IEnumerator ShowRoutine(string txt, float hold)
    {
        innerText.text = txt;

        // Fade-in
        yield return FadeTo(1f);
        yield return new WaitForSeconds(hold);

        // Fade-out
        yield return FadeTo(0f);
    }

    IEnumerator FadeTo(float targetAlpha)
    {
        float t = 0f;
        float start = innerText.alpha;

        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            float a = Mathf.Lerp(start, targetAlpha, t / fadeDuration);
            SetAlpha(a);
            yield return null;
        }

        SetAlpha(targetAlpha);
    }

    void SetAlpha(float a)
    {
        innerText.alpha = a;
    }
}
