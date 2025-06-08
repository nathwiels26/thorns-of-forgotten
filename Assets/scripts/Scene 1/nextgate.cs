using UnityEngine;

public class Nextgate : MonoBehaviour
{
    private bool isOpen = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !isOpen)
        {
            if (GameManager.instance != null && GameManager.instance.pearlCount >= GameManager.instance.pearlsRequiredToUnlock)
            {
                Debug.Log("🔓 Pintu terbuka dan transisi dimulai.");
                isOpen = true;

                // Ganti sprite jika ada
                SpriteRenderer sr = GetComponent<SpriteRenderer>();
                if (sr != null && GameManager.instance.openPearlGateSprite != null)
                    sr.sprite = GameManager.instance.openPearlGateSprite;

                // Optional: nonaktifkan collider agar tidak bisa diulang
                Collider2D col = GetComponent<Collider2D>();
                if (col != null)
                    col.enabled = false;

                // Transisi ke scene berikutnya
                GameManager.instance.TriggerSceneTransition();
            }
            else
            {
                Debug.Log("❌ Kamu belum mengumpulkan cukup permata.");
            }
        }
    }
}
