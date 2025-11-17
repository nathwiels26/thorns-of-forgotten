using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class GameManager3 : MonoBehaviour
{
    public static GameManager3 Instance;

    [Header("Lentera")]
    public int totalLentera = 8;
    [HideInInspector] public int lenteraMenyala = 0;

    [Header("Transisi Scene")]
    public string nextSceneName = "Scene4_LorongBerikutnya";
    public float delayBeforeSceneChange = 2f;
    public ScreenFader screenFader;

    bool sequenceStarted = false;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else { Destroy(gameObject); return; }
    }

    public void LenteraTelahMenyala()
    {
        if (sequenceStarted) return;

        lenteraMenyala++;
        Debug.Log($"🔥 Lentera {lenteraMenyala}/{totalLentera} telah menyala.");

        if (lenteraMenyala >= totalLentera)
        {
            sequenceStarted = true;
            StartCoroutine(GantiSceneCoroutine());
        }
    }

    IEnumerator GantiSceneCoroutine()
    {
        yield return new WaitForSeconds(delayBeforeSceneChange);

        if (screenFader != null)
            yield return StartCoroutine(screenFader.FadeOut());

        SceneManager.LoadScene(nextSceneName);
    }
}
