using UnityEngine;

public class TorchTrigger : MonoBehaviour
{
    [Header("Komponen Obor")]
    public TorchController torchController;
    private bool hasLit = false;

    private AudioSource audioSource; // 🔊 komponen audio

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();

        if (torchController != null)
        {
            torchController.UnlightTorch();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!hasLit && other.CompareTag("Player") && torchController != null)
        {
            // 🔐 Cek apakah pemain sudah bicara dengan NPC
            if (GameManager2.instance != null && GameManager2.instance.hasTalkedToNPC)
            {
                torchController.LightTorch();
                hasLit = true;

                // 🔊 Mainkan suara nyala obor
                if (audioSource != null)
                    audioSource.Play();

                GameManager2.instance.TorchLit();

                Debug.Log("🔥 Obor menyala: " + gameObject.name);
            }
            else
            {
                Debug.Log("🚫 Obor belum bisa dinyalakan. Bicara dengan NPC dulu.");
            }
        }
    }
}
