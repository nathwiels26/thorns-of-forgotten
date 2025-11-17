using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MusicMemoryManager : MonoBehaviour
{
    /* ───────── BELL REFERENCES ───────── */
    [Header("Bell References")] public BellClick[] bells;

    /* ───────── GAME SETTINGS ───────── */
    [Header("Game Settings")] public int[] rounds = { 4, 4, 6, 7 };
    private readonly List<BellClick> sequence = new();
    private int  currentRound   = 0;
    private int  currentIndex   = 0;
    private bool isPlayingSequence = false;   // kunci input bell saat diputar
    private bool hasStartedOnce   = false;    // tandai sudah pernah mulai

    /* ───────── FX SAAT SALAH ───────── */
    [Header("Fail FX")]
    public AudioClip glitchSFX;
    public GameObject glitchScreen;
    public TextMeshProUGUI glitchText;

    /* ───────── INTRO / ROUND TEXT ───────── */
    [Header("Intro FX")] public TextMeshProUGUI introText;
    public float introTextDuration = 2f;

    /* ───────── PLAYER CONTROL ───────── */
    [Header("Player Control")]
    public PlayerController playerController;

    /* ───────── RESPAWN & TRIGGER ───────── */
    [Header("Respawn & Trigger")]
    public Transform respawnPoint;          // posisi depan trigger
    public GameObject puzzleTrigger;        // trigger E, akan diaktifkan ulang

    /* ───────── SCENE CONTROL ───────── */
    [Header("Next Stage")] public string nextSceneName = "NextStageScene";

    private AudioSource audioSrc;

    /* =================================================================== */
    void Awake()
    {
        audioSrc = GetComponent<AudioSource>() ?? gameObject.AddComponent<AudioSource>();
        if (glitchScreen) glitchScreen.SetActive(false);
        if (introText)    introText.gameObject.SetActive(false);

        foreach (var b in bells)
            if (b) b.manager = this;           // daftarkan manager
    }

    /* =================================================================== */
    public void StartPuzzle()
    {
        hasStartedOnce = true;                // tandai sudah pernah mulai
        StartCoroutine(StartRoundRoutine());
    }

    public bool HasStartedOnce() => hasStartedOnce;

    /* ───────── INTRO + ROUND ROUTINE ───────── */
    IEnumerator StartRoundRoutine()
    {
        if (playerController) playerController.LockMovement(true);

        if (introText)
        {
            introText.text = $"<i>KAU INGAT BAIK BAIK SEMUA NADA INI!\nROUND {currentRound + 1}</i>";
            introText.gameObject.SetActive(true);
        }
        yield return new WaitForSeconds(introTextDuration);
        if (introText) introText.gameObject.SetActive(false);

        yield return StartCoroutine(PlayRound());

        if (playerController) playerController.LockMovement(false);
    }

    /* ───────── PLAY ROUND ───────── */
    IEnumerator PlayRound()
    {
        isPlayingSequence = true;
        currentIndex = 0;
        sequence.Clear();

        for (int i = 0; i < rounds[currentRound]; i++)
            sequence.Add(bells[Random.Range(0, bells.Length)]);

        Debug.Log($"🔔 ROUND {currentRound + 1} → {string.Join(",", sequence.ConvertAll(b => b.bellIndex))}");

        for (int i = 0; i < sequence.Count; i++)
        {
            BellClick bell = sequence[i];
            bool repeatedNext = (i < sequence.Count - 1 && bell == sequence[i + 1]);

            if (repeatedNext)
            {
                bell.Highlight(true);
                yield return new WaitForSeconds(2.6f);
                i++;  // lewati duplikat kedua
            }
            else
            {
                bell.Highlight(false);
                yield return new WaitForSeconds(1.1f);
            }
        }

        isPlayingSequence = false;
        Debug.Log("▶️ Pemain boleh mulai input.");
    }

    /* ───────── INPUT DARI BELL ───────── */
    public void PlayerInput(int bellIdx)
    {
        if (isPlayingSequence) return;

        int expected = sequence[currentIndex].bellIndex;
        if (bellIdx == expected)
        {
            currentIndex++;
            if (currentIndex >= sequence.Count)
            {
                currentRound++;
                if (currentRound >= rounds.Length)
                    SceneManager.LoadScene(nextSceneName);
                else
                    StartCoroutine(StartRoundRoutine());
            }
        }
        else
        {
            StartCoroutine(FailRoutine());
        }
    }

    /* ───────── BELL QUERY ───────── */
    public bool IsInputLocked() => isPlayingSequence;

    /* ───────── FAIL ROUTINE ───────── */
    IEnumerator FailRoutine()
    {
        if (glitchScreen) glitchScreen.SetActive(true);
        if (glitchText)   glitchText.text = "<i>KAU MELAKUKAN KESALAHAN YANG SAMA!</i>";
        if (glitchSFX)    audioSrc.PlayOneShot(glitchSFX);

        if (playerController) playerController.LockMovement(true);
        yield return new WaitForSeconds(2f);

        // sembunyikan FX
        if (glitchScreen) glitchScreen.SetActive(false);
        if (glitchText)   glitchText.text = "";

        // teleport player ke depan trigger
        if (playerController && respawnPoint)
            playerController.transform.position = respawnPoint.position;

        if (playerController) playerController.LockMovement(false);

        // aktifkan kembali trigger agar bisa ditekan ulang
        if (puzzleTrigger) puzzleTrigger.SetActive(true);
    }
}
