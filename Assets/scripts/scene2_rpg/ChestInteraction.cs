using UnityEngine;

[RequireComponent(typeof(BoxCollider2D), typeof(SpriteRenderer), typeof(AudioSource))]
public class ChestInteraction : MonoBehaviour
{
    [Header("Gambar Peti")]
    public Sprite petiTerbuka;

    [Header("Item")]
    public GameObject itemPrefab;       // Boleh kosong/null jika peti kosong
    public Transform spawnPoint;

    [Header("Audio")]
    public AudioClip bukaSound;

    private bool sudahDibuka = false;
    private SpriteRenderer sr;
    private AudioSource audioSrc;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        audioSrc = GetComponent<AudioSource>();

        BoxCollider2D col = GetComponent<BoxCollider2D>();
        col.isTrigger = true;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (sudahDibuka) return;
        if (!other.CompareTag("Player")) return;

        sudahDibuka = true;

        // Ganti sprite
        if (petiTerbuka != null) sr.sprite = petiTerbuka;

        // Suara buka peti
        if (bukaSound != null) audioSrc.PlayOneShot(bukaSound);

       // Hitung posisi spawn
Vector3 posisiSpawn;

if (spawnPoint != null)
{
    posisiSpawn = spawnPoint.position;
}
else
{
    // Akurat: spawn tepat di bawah sprite (berdasarkan visual peti)
    float offsetY = 0.2f; // Jarak kecil dari bawah peti
    float bawahPeti = sr.bounds.min.y;
    float tengahX   = sr.bounds.center.x;

    posisiSpawn = new Vector3(tengahX, bawahPeti - offsetY, transform.position.z);
}


        // Apakah peti ada isinya?
        if (itemPrefab != null)
        {
            Instantiate(itemPrefab, posisiSpawn, Quaternion.identity);
            Debug.Log("📦 Item berhasil di-spawn dari peti.");
        }
        else
        {
            Debug.Log("⚠️ Peti kosong.");
            NotifikasiUI.Instance.Tampilkan("Peti kosong...");
        }
    }
}
