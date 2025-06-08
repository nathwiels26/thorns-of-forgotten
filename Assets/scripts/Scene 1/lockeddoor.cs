using UnityEngine;

[RequireComponent(typeof(Collider2D), typeof(SpriteRenderer))]
public class LockedDoor : MonoBehaviour
{
    public Sprite openDoorSprite;          // drag sprite pintu terbuka di Inspector
    public AudioSource openSFX;            // drag AudioSource pintu ke sini via Inspector

    private bool isOpen = false;

    private Collider2D doorCollider;
    private SpriteRenderer spriteRenderer;

    void Awake()
    {
        doorCollider   = GetComponent<Collider2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        // Pastikan collider BUKAN trigger agar benar-benar memblokir player
        doorCollider.isTrigger = false;
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (isOpen) return; // sudah terbuka → abaikan

        if (other.collider.CompareTag("Player"))
        {
            if (GameManager.instance != null && GameManager.instance.hasKey)
            {
                Debug.Log("🚪 Pintu terbuka!");
                isOpen = true;

                // Ganti sprite & nonaktifkan collider supaya bisa dilewati
                if (openDoorSprite != null)
                    spriteRenderer.sprite = openDoorSprite;

                doorCollider.enabled = false;

                // 🔊 Mainkan suara pintu terbuka
                if (openSFX != null)
                {
                    openSFX.Play();
                    Debug.Log("SFX pintu terbuka dimainkan.");
                }

                // Buang kunci & sembunyikan ikon
                GameManager.instance.UseKey();
            }
            else
            {
                Debug.Log("❌ Pintu terkunci. Butuh kunci.");
            }
        }
    }
}
