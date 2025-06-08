using UnityEngine;

public class KeyItem : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && GameManager.instance != null)
        {
            Debug.Log("🔑 Kunci diambil!");

            // Update status kunci melalui GameManager
            GameManager.instance.CollectKey();

            // Hapus objek kunci dari scene
            Destroy(gameObject);
        }
    }
}
