using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

[RequireComponent(typeof(Collider2D))]           // pastikan ada trigger collider
public class PintuExit : MonoBehaviour
{
    /*────────────────────────────
     *  REFERENSI PINTU
     *───────────────────────────*/
    [Header("Pintu (opsional)")]
    public SpriteRenderer pintuSprite;   // drag SpriteRenderer pintu (boleh kosong)
    public Collider2D    pintuCollider;  // drag collider pintu  (boleh kosong)

    /*────────────────────────────
     *  FADE & SCENE
     *───────────────────────────*/
    [Header("Transisi Fade")]
    public GameObject fadePanel;         // panel hitam ber-CanvasGroup
    public float durasiFade = 1.2f;      // sedikit lebih lambat → fade terasa
    public string namaSceneBerikutnya;   // isi persis di Build Settings

    /*────────────────────────────*/
    bool sudahMasuk = false;

    /*────────────────────────────
     *  TRIGGER MASUK
     *───────────────────────────*/
    void OnTriggerEnter2D(Collider2D other)
    {
        if (sudahMasuk) return;                      // sudah proses
        if (!other.CompareTag("Player")) return;     // bukan player

        if (!GameManager4.Instance.SemuaItemDisetor())
        {
            Debug.Log("🔒 Item belum lengkap – pintu terkunci.");
            return;
        }

        sudahMasuk = true;
        Debug.Log("📦 Dua item disetor – mulai fade & load.");

        // ── 1) Hilangkan pintu tanpa mematikan GameObject trigger
        if (pintuCollider != null) pintuCollider.enabled = false;
        if (pintuSprite   != null) pintuSprite.enabled   = false;

        // ── 2) Mulai fade & ganti scene
        StartCoroutine(FadeAndLoad());
    }

    /*────────────────────────────
     *  COROUTINE FADE & LOAD
     *───────────────────────────*/
    IEnumerator FadeAndLoad()
    {
        CanvasGroup cg = null;

        if (fadePanel != null)
        {
            fadePanel.SetActive(true);

            // pastikan ada CanvasGroup
            cg = fadePanel.GetComponent<CanvasGroup>();
            if (cg == null) cg = fadePanel.AddComponent<CanvasGroup>();

            cg.alpha = 0f;
        }

        float t = 0f;
        while (t < durasiFade)
        {
            t += Time.deltaTime;
            if (cg != null) cg.alpha = Mathf.Clamp01(t / durasiFade);
            yield return null;
        }

        // jeda hitam 0.4 detik agar transisi terasa
        yield return new WaitForSeconds(0.4f);

        Debug.Log("🌒 Memuat scene: " + namaSceneBerikutnya);
        SceneManager.LoadScene(namaSceneBerikutnya);
    }
}
