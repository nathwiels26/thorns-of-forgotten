using UnityEngine;
using TMPro;
using System.Collections;

public class MonologController : MonoBehaviour
{
    [Header("UI & Teks")]
    public GameObject monologUI;
    public TextMeshProUGUI monologText;
    public GameObject blurOverlay;

    [TextArea(3, 10)]
    public string[] monologLines;

    [Header("Typing & Delay")]
    public float typingSpeed = 0.03f;
    public float inputDelayAfterTyping = 1.0f; // 🕒 Delay setelah kalimat selesai

    [Header("SFX")]
    public AudioSource sfxSource;
    public AudioClip lineSfx;

    private int index = 0;
    private bool isMonolog = false;
    private bool isTyping = false;
    private bool canPressSpace = false;

    private Coroutine typingCR;

    void Start()
    {
        monologUI.SetActive(false);
        blurOverlay.SetActive(false);
        StartMonolog();
    }

    void Update()
    {
        if (!isMonolog || !canPressSpace) return;

        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (isTyping)
            {
                StopCoroutine(typingCR);
                monologText.text = monologLines[index];
                isTyping = false;
                StartCoroutine(DelayAfterTyping());
            }
            else
            {
                index++;
                if (index < monologLines.Length)
                {
                    typingCR = StartCoroutine(TypeLine(monologLines[index]));
                }
                else
                {
                    EndMonolog();
                }
            }
        }
    }

    public void StartMonolog()
    {
        isMonolog = true;
        index = 0;
        monologUI.SetActive(true);
        blurOverlay.SetActive(true);
        if (GameManager2.instance) GameManager2.instance.canMove = false;

        typingCR = StartCoroutine(TypeLine(monologLines[index]));
    }

    void EndMonolog()
{
    isMonolog = false;
    monologUI.SetActive(false);
    blurOverlay.SetActive(false);

    // Bersihkan teks agar tidak tertinggal
    monologText.text = "";

    // Aktifkan pergerakan player setelah monolog
    if (GameManager2.instance != null)
        GameManager2.instance.canMove = true;
}


    IEnumerator TypeLine(string line)
    {
        isTyping = true;
        canPressSpace = false;
        monologText.text = "";

        if (sfxSource && lineSfx)
            sfxSource.PlayOneShot(lineSfx);

        foreach (char c in line)
        {
            monologText.text += c;
            yield return new WaitForSeconds(typingSpeed);
        }

        isTyping = false;
        StartCoroutine(DelayAfterTyping());
    }

    IEnumerator DelayAfterTyping()
    {
        canPressSpace = false;
        yield return new WaitForSeconds(inputDelayAfterTyping);
        canPressSpace = true;
    }
}
