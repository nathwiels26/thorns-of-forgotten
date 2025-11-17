using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(BoxCollider2D), typeof(SpriteRenderer))]
public class PintuKunci : MonoBehaviour
{
    [Header("Syarat Minimum")]
    [Tooltip("Jumlah obor yang harus dinyalakan untuk membuka pintu")]
    public int requiredTorches = 5;

    [Header("Scene Tujuan")]
    [Tooltip("Nama scene yang akan dimuat setelah pemain melewati pintu")]
    public string namaSceneTujuan = "Scene2_RPG";

    //───────────────────────────────────────────────────────────
    BoxCollider2D   _col;
    SpriteRenderer  _rend;
    bool            _siapPindahScene = false;   // true setelah pintu terbuka

    //───────────────────────────────────────────────────────────
    void Awake()
    {
        _col  = GetComponent<BoxCollider2D>();
        _rend = GetComponent<SpriteRenderer>();

        // ⛔ Pintu tertutup secara fisik: collider padat (isTrigger = false)
        _col.isTrigger = false;
        _col.enabled   = true;
    }

    // Dipanggil GameManager2 setelah setiap obor dinyalakan
    public void CobaBukaPintu()
    {
        if (_siapPindahScene) return; // sudah terbuka? keluar

        int lit = GameManager2.instance?.torchesLit ?? 0;
        if (lit >= requiredTorches)
        {
            BukaPintu();
        }
        else
        {
            Debug.Log($"🔒 [PintuKunci] Belum cukup obor ({lit}/{requiredTorches})", this);
        }
    }

    void BukaPintu()
    {
        // 1) Jadikan collider trigger supaya bisa ditembus & dideteksi
        _col.isTrigger = true;

        // 2) Hilangkan visual pintu (opsional: ganti animasi di sini)
        if (_rend != null) _rend.enabled = false;

        _siapPindahScene = true;
        Debug.Log("🔓 [PintuKunci] Pintu terbuka! Menunggu player lewat...", this);
    }

    // Player menyentuh area pintu yang kini trigger
    void OnTriggerEnter2D(Collider2D other)
    {
        if (!_siapPindahScene) return;
        if (!other.CompareTag("Player")) return;

        Debug.Log($"✅ [PintuKunci] Player melewati pintu. Pindah ke scene: {namaSceneTujuan}");

        if (!Application.CanStreamedLevelBeLoaded(namaSceneTujuan))
        {
            Debug.LogError("🚫 Scene tidak ditemukan di Build Settings: " + namaSceneTujuan);
            return;
        }

        if (SceneTransitionManager.instance != null)
        {
            SceneTransitionManager.instance.FadeLoadScene(namaSceneTujuan);
        }
        else
        {
            SceneManager.LoadScene(namaSceneTujuan); // fallback
        }
    }

#if UNITY_EDITOR
    void OnDrawGizmos()
    {
        Gizmos.color = _siapPindahScene ? Color.green : Color.red;
        Gizmos.DrawWireCube(transform.position, new Vector3(1f, 2f, 0f));
    }
#endif
}
