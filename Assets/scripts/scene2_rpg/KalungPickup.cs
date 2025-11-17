using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class KalungPickup : MonoBehaviour
{
    [Header("Pengaturan Kalung")]
    public string namaItem = "Kalung";

    private AudioSource audioSrc;

    void Start()
    {
        audioSrc = GetComponent<AudioSource>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log($"💠 Pemain mengambil item: {namaItem}");

            // Mainkan suara pickup
            if (audioSrc != null && audioSrc.clip != null)
            {
                AudioSource.PlayClipAtPoint(audioSrc.clip, transform.position);
            }

            // Tandai bahwa kalung telah diambil
            GameManager4.Instance.KalungDiambil();

            // Tampilkan notifikasi
            NotifikasiUI.Instance.Tampilkan($"Kamu mendapatkan {namaItem}!");

            // Hancurkan objek
            Destroy(gameObject);
        }
    }
}
