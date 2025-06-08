using UnityEngine;

public class PlayerSFX : MonoBehaviour
{
    [Header("Audio Sources")]
    public AudioSource langkahSFX;
    public AudioSource tabrakSFX;
    public AudioSource ambilSFX;

    [Header("Langkah Settings")]
    public float langkahDelay = 0.3f; // jeda antar suara langkah

    private float langkahTimer = 0f;

    void Start()
    {
        // Debug koneksi audio
        if (langkahSFX == null) Debug.LogWarning("LangkahSFX belum diatur!");
        if (tabrakSFX == null) Debug.LogWarning("TabrakSFX belum diatur!");
        if (ambilSFX == null) Debug.LogWarning("AmbilSFX belum diatur!");

        Debug.Log("PlayerSFX siap.");
    }

    void Update()
    {
        // Deteksi tombol WASD ditekan
        bool isMoving =
            Input.GetKey(KeyCode.W) ||
            Input.GetKey(KeyCode.A) ||
            Input.GetKey(KeyCode.S) ||
            Input.GetKey(KeyCode.D);

        if (isMoving)
        {
            langkahTimer -= Time.deltaTime;
            if (langkahTimer <= 0f && langkahSFX != null)
            {
                langkahSFX.Play();
                Debug.Log("Langkah dimainkan");
                langkahTimer = langkahDelay;
            }
        }
        else
        {
            langkahTimer = 0f; // Reset saat diam
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log("Menabrak objek: " + collision.collider.name);

        if (collision.collider.CompareTag("Wall"))
        {
            if (tabrakSFX != null)
            {
                tabrakSFX.Play();
                Debug.Log("Tabrak tembok! SFX dimainkan.");
            }
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Menyentuh trigger: " + other.name);

        if (other.CompareTag("pearl"))
        {
            if (ambilSFX != null)
            {
                ambilSFX.Play();
                Debug.Log("Mengambil permata! SFX dimainkan.");
            }

            // Opsional: hancurkan permata setelah diambil
            Destroy(other.gameObject);
        }
    }
}
