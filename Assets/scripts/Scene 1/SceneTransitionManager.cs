using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class SceneTransitionManager : MonoBehaviour
{
    public static SceneTransitionManager instance;

    [Header("UI Transisi")]
    public Image fadePanel;
    public TextMeshProUGUI loadingText;
    public Image loadingBarFill;

    public float fadeDuration = 1f;

    void Awake()
    {
        if (instance == null) instance = this;
        else Destroy(gameObject);

        // Pastikan semua UI dimatikan di awal
        if (fadePanel != null)
        {
            var c = fadePanel.color;
            c.a = 0;
            fadePanel.color = c;
            fadePanel.gameObject.SetActive(false);
        }

        loadingText?.gameObject.SetActive(false);
        loadingBarFill?.transform.parent.gameObject.SetActive(false);
    }

    public void FadeLoadScene(string namaScene)
    {
        StartCoroutine(FadeAndLoad(namaScene));
    }

    IEnumerator FadeAndLoad(string namaScene)
    {
        // Tampilkan fade panel & loading
        fadePanel.gameObject.SetActive(true);
        loadingText.gameObject.SetActive(true);
        loadingBarFill.transform.parent.gameObject.SetActive(true);

        // Fade in (alpha 0 ➜ 1)
        float t = 0;
        Color c = fadePanel.color;
        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            c.a = Mathf.Lerp(0, 1, t / fadeDuration);
            fadePanel.color = c;
            yield return null;
        }

        // Mulai load scene async
        AsyncOperation op = SceneManager.LoadSceneAsync(namaScene);
        op.allowSceneActivation = false;

        while (op.progress < 0.9f)
        {
            loadingBarFill.fillAmount = op.progress;
            yield return null;
        }

        // 0.9 artinya scene sudah siap, kita tinggal nunggu 1 detik
        loadingBarFill.fillAmount = 1f;
        yield return new WaitForSeconds(1f);

        op.allowSceneActivation = true;
    }
}
