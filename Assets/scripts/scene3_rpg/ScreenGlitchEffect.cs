using UnityEngine;

public class ScreenGlitchEffect : MonoBehaviour
{
    public static ScreenGlitchEffect Instance;
    public CanvasGroup glitchCanvas;
    public float duration = 1f;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void PlayGlitch()
    {
        StartCoroutine(FlashGlitch());
    }

    private System.Collections.IEnumerator FlashGlitch()
    {
        glitchCanvas.alpha = 1;
        yield return new WaitForSeconds(duration);
        glitchCanvas.alpha = 0;
    }
}
