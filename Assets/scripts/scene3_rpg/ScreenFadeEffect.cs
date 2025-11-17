using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class ScreenFadeEffect : MonoBehaviour
{
    public static ScreenFadeEffect Instance;

    [Header("UI Panel Gelap")]
    public Image fadePanel;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);

        if (fadePanel != null)
        {
            // Atur panel agar tidak terlihat dan tidak aktif sejak awal
            fadePanel.color = new Color(0, 0, 0, 0);
            fadePanel.gameObject.SetActive(false);
        }
    }

    public void SetBlack(bool aktif)
    {
        if (fadePanel != null)
        {
            fadePanel.color = aktif ? Color.black : new Color(0, 0, 0, 0);
            fadePanel.gameObject.SetActive(aktif);
        }
    }

    public IEnumerator FadeToBlackThenReveal(float durasiHitam = 1f, float durasiTerang = 1.5f)
    {
        if (fadePanel == null) yield break;

        fadePanel.gameObject.SetActive(true);
        fadePanel.color = Color.black;

        yield return new WaitForSeconds(durasiHitam);

        float t = 0f;
        while (t < durasiTerang)
        {
            float alpha = Mathf.Lerp(1f, 0f, t / durasiTerang);
            fadePanel.color = new Color(0, 0, 0, alpha);
            t += Time.deltaTime;
            yield return null;
        }

        fadePanel.color = new Color(0, 0, 0, 0);
        fadePanel.gameObject.SetActive(false);
    }
}
