using UnityEngine;

public class PearlItem : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // Panggil fungsi di GameManager untuk menambah jumlah pearl dan tampilkan notifikasi
            GameManager.instance.CollectPearl();

            // Hapus permata dari scene
            Destroy(gameObject);
        }
    }
}
