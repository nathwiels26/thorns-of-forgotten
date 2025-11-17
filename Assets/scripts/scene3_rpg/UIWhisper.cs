using UnityEngine;
using TMPro;

public class UIWhisper : MonoBehaviour
{
    public static UIWhisper Instance;
    public TextMeshProUGUI whisperText;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void ShowWhisper(string text, float duration = 2f)
    {
        StopAllCoroutines();
        StartCoroutine(ShowThenHide(text, duration));
    }

    private System.Collections.IEnumerator ShowThenHide(string text, float duration)
    {
        whisperText.text = text;
        whisperText.enabled = true;
        yield return new WaitForSeconds(duration);
        whisperText.enabled = false;
    }
}
