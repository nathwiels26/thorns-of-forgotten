using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class PedangPickup : MonoBehaviour
{
    [Header("Pengaturan Pedang")]
    public string namaItem = "Pedang";

    private AudioSource audioSrc;

    void Start()
    {
        audioSrc = GetComponent<AudioSource>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log($"🗡️ Pemain mengambil item: {namaItem}");

            // Mainkan suara pickup
            if (audioSrc != null && audioSrc.clip != null)
            {
                AudioSource.PlayClipAtPoint(audioSrc.clip, transform.position);
            }

            // Tandai bahwa pedang telah diambil
            GameManager4.Instance.PedangDiambil();

            // Tampilkan notifikasi
            NotifikasiUI.Instance.Tampilkan($"Kamu mendapatkan {namaItem}!");

            // Hancurkan pedang
            Destroy(gameObject);
        }
    }
}