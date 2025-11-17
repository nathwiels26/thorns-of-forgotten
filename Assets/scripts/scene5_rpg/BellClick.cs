using System.Collections;
using UnityEngine;

[RequireComponent(typeof(AudioSource), typeof(SpriteRenderer), typeof(BoxCollider2D))]
public class BellClick : MonoBehaviour
{
    [Header("Bell Settings")]
    public int bellIndex;                      // 0=●, 1=♫, 2=◆, 3=▣
    public MusicMemoryManager manager;         // Di-assign otomatis dari MusicMemoryManager
    public AudioClip bellSFX;

    private SpriteRenderer sr;
    private AudioSource audioSrc;

    /* ─────────────────────────────── */
    private void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        audioSrc = GetComponent<AudioSource>() ?? gameObject.AddComponent<AudioSource>();

        if (sr == null)
            Debug.LogError($"[BellClick] SpriteRenderer tidak ditemukan di {name}!");

        if (audioSrc == null)
            Debug.LogError($"[BellClick] AudioSource tidak ditemukan di {name}!");

        Debug.Log($"[BellClick] Terdaftar: {name} (bellIndex={bellIndex})");
    }

    /* ─────────────────────────────── */
    private void OnMouseDown()
    {
        if (manager == null)
        {
            Debug.LogError($"[BellClick] Manager belum di-assign di {name}");
            return;
        }

        // 🔒 Jangan bisa diklik kalau input sedang dikunci (urutan cahaya)
        if (manager.IsInputLocked())
        {
            Debug.Log($"[BellClick] Input dikunci. {name} diabaikan.");
            return;
        }

        Debug.Log($"[BellClick] Diklik: {name} (index {bellIndex})");

        if (bellSFX != null && audioSrc != null)
            audioSrc.PlayOneShot(bellSFX);
        else
            Debug.LogWarning($"[BellClick] BellSFX kosong di {name}");

        manager.PlayerInput(bellIndex);
    }

    /* ─────────────────────────────── */
    public void Highlight(bool isRepeated = false)
    {
        StartCoroutine(FlashSequence(isRepeated));
    }

    private IEnumerator FlashSequence(bool isRepeated)
    {
        if (sr == null) yield break;

        Color original = sr.color;

        if (!isRepeated)
        {
            Debug.Log($"[BellClick] {name} menyala 1x");
            sr.color = Color.yellow;
            yield return new WaitForSeconds(1f);
            sr.color = original;
        }
        else
        {
            Debug.Log($"[BellClick] {name} menyala 2x (berulang)");
            sr.color = Color.yellow;
            yield return new WaitForSeconds(1f);

            sr.color = original;
            yield return new WaitForSeconds(0.5f);

            sr.color = Color.yellow;
            yield return new WaitForSeconds(1f);

            sr.color = original;
        }
    }
}
