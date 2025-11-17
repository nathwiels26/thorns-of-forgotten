using System.Collections;
using UnityEngine;
using TMPro;

public class RoomKiriManager : MonoBehaviour
{
    /* ───────── Scene References ───────── */
    [Header("Scene Objects")]
    public GameObject doorObject;              // pintu (inactive di awal)
    public GameObject entryTrigger;            // trigger collider
    public GameObject jocelynObject;           // Jocelyn (inactive di awal)
    public cameramovement camMoveScript;       // kamera follow player
    public PlayerController playerController;  // drag Player ke sini

    /* ───────── Audio ───────── */
    [Header("SFX (1-shot)")]
    public AudioClip doorLockSFX;
    public AudioClip jumpScareSFX;
    public AudioClip evilLaughSFX;
    private AudioSource sfxSource;             // SFX (pintu, jumpscare, tawa)

    [Header("Voice Line")]
    private AudioSource voiceSource;           // VO narasi Jocelyn

    /* ───────── UI ───────── */
    [Header("UI")]
    public GameObject instructionPanel;        // panel instruksi
    public TextMeshProUGUI instructionText;

    /* ───────── Dialog Data ───────── */
    [Header("Narration (set di Inspector)")]
    public DialogLine[] lines;                 // isi teks + clip suara

    /* ───────── State ───────── */
    private bool started = false;

    /* ------------------------------------------------------------------- */
    void Awake()
    {
        // Tambahkan dua AudioSource: satu untuk SFX, satu untuk VO
        sfxSource   = gameObject.AddComponent<AudioSource>();
        voiceSource = gameObject.AddComponent<AudioSource>();

        // Pastikan semua object awalnya mati
        doorObject.SetActive(false);
        jocelynObject.SetActive(false);
        instructionPanel.SetActive(false);
    }

    /* ------------------------------------------------------------------- */
    public void StartSequence()
    {
        if (started) return;
        started = true;

        entryTrigger.SetActive(false);   // hindari retrigger
        StartCoroutine(EventFlow());
    }

    /* ------------------------------------------------------------------- */
    IEnumerator EventFlow()
    {
        // Blokir pergerakan pemain
        if (playerController != null)
            playerController.enabled = false;

        /* 1️⃣  Pintu muncul + SFX */
        doorObject.SetActive(true);
        sfxSource.PlayOneShot(doorLockSFX);

        /* 2️⃣  Kamera ke Jocelyn + jumpscare */
        camMoveScript.enabled = false;
        jocelynObject.SetActive(true);

        Vector3 camStart  = Camera.main.transform.position;
        Vector3 camTarget = jocelynObject.transform.position;
        camTarget.z       = camStart.z;

        float t = 0f;
        sfxSource.PlayOneShot(jumpScareSFX);
        while (t < 0.5f)
        {
            t += Time.deltaTime;
            Camera.main.transform.position =
                Vector3.Lerp(camStart, camTarget, t / 0.5f);
            yield return null;
        }

        /* 3️⃣  Tawa */
        sfxSource.PlayOneShot(evilLaughSFX);
        yield return new WaitForSeconds(evilLaughSFX.length * 0.8f);

        /* 4️⃣  Narasi (teks + voice) */
        instructionPanel.SetActive(true);
        foreach (DialogLine line in lines)
        {
            instructionText.text = $"<i>{line.text}</i>";
            if (line.voiceLine != null)
                voiceSource.PlayOneShot(line.voiceLine);

            float wait = (line.voiceLine != null) ? line.voiceLine.length : 3f;
            yield return new WaitForSeconds(wait + 0.3f);
        }
        instructionPanel.SetActive(false);

        /* ✨ Matikan Jocelyn setelah dialog selesai */
        jocelynObject.SetActive(false);

        /* 5️⃣  Kamera kembali ke player */
        t = 0f;
        Vector3 playerPos = camMoveScript.Target.position;
        playerPos.z = camStart.z;
        while (t < 0.5f)
        {
            t += Time.deltaTime;
            Camera.main.transform.position =
                Vector3.Lerp(camTarget, playerPos, t / 0.5f);
            yield return null;
        }
        camMoveScript.enabled = true;

        // Kembalikan kontrol ke pemain
        if (playerController != null)
            playerController.enabled = true;
    }
}

/* ───────── Struct DialogLine ───────── */
[System.Serializable]
public class DialogLine
{
    [TextArea(2, 4)] public string text;   // teks ditampilkan
    public AudioClip  voiceLine;           // clip suara (boleh kosong)
}
