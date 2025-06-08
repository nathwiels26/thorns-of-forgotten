using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header("Key Settings")]
    public bool hasKey = false;
    public GameObject keyIconUI; // Taruh UI ikon kunci di Inspector

    [Header("NPC Interaction")]
    public bool hasTalkedToNPC = false;

    [Header("Gate (Pagar) Settings")]
    public GameObject lockedGateObject; // Objek pagar yang akan dibuka
    public Sprite openGateSprite;       // Sprite pagar terbuka

    [Header("Pearl Settings")]
    public int pearlCount = 0;
    public int pearlsRequiredToUnlock = 3;
    public int totalPearlsRequired = 4;
    public GameObject lockedPearlGate; // Drag pintu yang terkunci ke sini
    public Sprite openPearlGateSprite;
    public string nextSceneName; // Nama scene selanjutnya
    public GameObject fadePanel; // Panel hitam untuk transisi fade
    public TextMeshProUGUI pearlNotificationText; // Taruh Text TMP di Inspector untuk notifikasi

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);

            if (keyIconUI != null)
                keyIconUI.SetActive(false);

            if (pearlNotificationText != null)
                pearlNotificationText.gameObject.SetActive(false);

            if (fadePanel != null)
                fadePanel.SetActive(false);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            ResetProgress();
            Debug.Log("🔁 Reset status progress.");
        }
    }

    // === Kunci ===
    public void CollectKey()
    {
        hasKey = true;
        Debug.Log("🔑 Kunci berhasil diambil!");

        if (keyIconUI != null)
            keyIconUI.SetActive(true);
    }

    public void UseKey()
    {
        hasKey = false;
        Debug.Log("🗝️ Kunci telah digunakan!");

        if (keyIconUI != null)
            keyIconUI.SetActive(false);
    }

    // === NPC ===
    public void TalkToNPC()
    {
        hasTalkedToNPC = true;
        Debug.Log("🗣️ Pemain sudah berbicara dengan NPC.");
        OpenLockedGate();
    }

    private void OpenLockedGate()
    {
        if (lockedGateObject != null && openGateSprite != null)
        {
            SpriteRenderer sr = lockedGateObject.GetComponent<SpriteRenderer>();
            Collider2D col = lockedGateObject.GetComponent<Collider2D>();

            if (sr != null) sr.sprite = openGateSprite;
            if (col != null) col.enabled = false;

            Debug.Log("✅ Pagar berhasil dibuka setelah bicara dengan NPC.");
        }
        else
        {
            Debug.LogWarning("⚠️ lockedGateObject atau openGateSprite belum diatur di Inspector.");
        }
    }

    // === Pearl ===
    public void CollectPearl()
    {
        pearlCount++;

        ShowPearlNotification("💎 Permata Ajaib ke-" + pearlCount + " ditemukan!");

        if (pearlCount >= pearlsRequiredToUnlock)
        {
            OpenPearlGate();
        }
    }

    void OpenPearlGate()
    {
        if (lockedPearlGate != null && openPearlGateSprite != null)
        {
            SpriteRenderer sr = lockedPearlGate.GetComponent<SpriteRenderer>();
            Collider2D col = lockedPearlGate.GetComponent<Collider2D>();

            if (sr != null) sr.sprite = openPearlGateSprite;
            if (col != null) col.enabled = false;

            Debug.Log("🔓 Pintu ke dunia berikutnya terbuka!");
        }
    }

    public void TriggerSceneTransition()
    {
        if (pearlCount >= pearlsRequiredToUnlock && !string.IsNullOrEmpty(nextSceneName))
        {
            StartCoroutine(FadeAndLoadScene());
        }
    }

    private IEnumerator FadeAndLoadScene()
    {
        if (fadePanel != null)
        {
            fadePanel.SetActive(true);
            CanvasGroup cg = fadePanel.GetComponent<CanvasGroup>();
            if (cg != null)
            {
                cg.alpha = 0f;
                while (cg.alpha < 1f)
                {
                    cg.alpha += Time.deltaTime;
                    yield return null;
                }
            }
            yield return new WaitForSeconds(1f);
        }
        SceneManager.LoadScene(nextSceneName);
    }

    private void ShowPearlNotification(string message)
    {
        if (pearlNotificationText != null)
        {
            pearlNotificationText.text = message;
            StopAllCoroutines();
            StartCoroutine(ShowPearlText());
        }
    }

    private IEnumerator ShowPearlText()
    {
        pearlNotificationText.gameObject.SetActive(true);
        yield return new WaitForSeconds(2f);
        pearlNotificationText.gameObject.SetActive(false);
    }

    // === RESET ===
    public void ResetProgress()
    {
        hasKey = false;
        hasTalkedToNPC = false;
        pearlCount = 0;

        if (keyIconUI != null)
            keyIconUI.SetActive(false);

        if (pearlNotificationText != null)
            pearlNotificationText.gameObject.SetActive(false);

        if (lockedGateObject != null && openGateSprite != null)
        {
            SpriteRenderer sr = lockedGateObject.GetComponent<SpriteRenderer>();
            Collider2D col = lockedGateObject.GetComponent<Collider2D>();

            if (sr != null) sr.sprite = null;
            if (col != null) col.enabled = true;
        }

        if (lockedPearlGate != null && openPearlGateSprite != null)
        {
            SpriteRenderer sr = lockedPearlGate.GetComponent<SpriteRenderer>();
            Collider2D col = lockedPearlGate.GetComponent<Collider2D>();

            if (sr != null) sr.sprite = null;
            if (col != null) col.enabled = true;
        }

        if (fadePanel != null)
            fadePanel.SetActive(false);
    }
}
