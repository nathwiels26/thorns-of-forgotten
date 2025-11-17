using UnityEngine;
using UnityEngine.Rendering.Universal;

[RequireComponent(typeof(Light2D), typeof(Collider2D))]
public class TorchController : MonoBehaviour
{
    [Header("Status Obor")]
    public bool isLit = false;

    [Header("Pengaturan Interaksi")]
    public bool canBeTriggered = true; // Kalau true: menyala saat pemain menyentuh
    public bool onlyAfterTalkToNPC = true; // Hanya nyala kalau sudah bicara dengan NPC

    private Light2D torchLight;

    private void Awake()
    {
        torchLight = GetComponent<Light2D>();
        torchLight.enabled = false;
        isLit = false;

        // Jika collider bukan trigger, ubah
        Collider2D col = GetComponent<Collider2D>();
        if (!col.isTrigger)
        {
            col.isTrigger = true;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!canBeTriggered) return;

        if (other.CompareTag("Player"))
        {
            if (onlyAfterTalkToNPC)
            {
                if (GameManager.instance != null && GameManager.instance.hasTalkedToNPC)
                {
                    LightTorch();
                }
                else
                {
                    Debug.Log("❌ Obor belum bisa dinyalakan. Bicaralah dengan NPC dulu.");
                }
            }
            else
            {
                LightTorch();
            }
        }
    }

    public void LightTorch()
    {
        if (!isLit)
        {
            isLit = true;
            torchLight.enabled = true;
            Debug.Log("🔥 Obor menyala: " + gameObject.name);
        }
    }

    public void UnlightTorch()
    {
        if (isLit)
        {
            isLit = false;
            torchLight.enabled = false;
            Debug.Log("💤 Obor padam: " + gameObject.name);
        }
    }
}
