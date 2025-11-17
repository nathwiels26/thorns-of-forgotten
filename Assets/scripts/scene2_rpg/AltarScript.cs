using UnityEngine;

public class AltarScript : MonoBehaviour
{
    [Header("Referensi Objek")]
    public GameObject pintu;       // Pintu yang dibuka setelah setor
    public GameObject efekVisual;  // Cahaya / api yang menyala di altar

    [Header("Pengaturan")]
    public KeyCode tombolSetor = KeyCode.E; // Tombol interaksi

    bool playerDekat = false;
    bool sudahAktif  = false;

    void Update()
    {
        if (!playerDekat || sudahAktif) return;

        if (Input.GetKeyDown(tombolSetor))
        {
            bool setorBerhasil = false;

            if (GameManager4.Instance.sudahAmbilPedang &&
                !GameManager4.Instance.sudahSetorPedang)
            {
                GameManager4.Instance.SetorPedang();
                setorBerhasil = true;
            }

            if (GameManager4.Instance.sudahAmbilKalung &&
                !GameManager4.Instance.sudahSetorKalung)
            {
                GameManager4.Instance.SetorKalung();
                setorBerhasil = true;
            }

            if (setorBerhasil)
            {
                NotifikasiUI.Instance.Tampilkan("Item disetor ke altar!");
            }
            else
            {
                NotifikasiUI.Instance.Tampilkan("Tidak ada item yang bisa disetor.");
            }

            if (GameManager4.Instance.SemuaItemDisetor())
            {
                RitualLengkap();
            }
        }
    }

    void RitualLengkap()
    {
        sudahAktif = true;

        // Ubah cara "menghilangkan" pintu agar tidak ganggu coroutine
        if (pintu != null)
        {
            Collider2D col = pintu.GetComponent<Collider2D>();
            if (col != null) col.enabled = false;

            SpriteRenderer sr = pintu.GetComponent<SpriteRenderer>();
            if (sr != null) sr.enabled = false;

            Debug.Log("🚪 Pintu dinonaktifkan (collider dan sprite dimatikan).");
        }

        if (efekVisual != null) efekVisual.SetActive(true);

        Debug.Log("🎉 Semua item disetor! Pintu terbuka & efek menyala.");
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) playerDekat = true;
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player")) playerDekat = false;
    }
}
