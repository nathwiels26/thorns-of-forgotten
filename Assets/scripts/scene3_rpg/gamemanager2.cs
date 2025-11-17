using UnityEngine;

public class GameManager2 : MonoBehaviour
{
    public static GameManager2 instance;

    [Header("Pintu dan Obor")]
    public PintuKunci pintuKunci;
    public int torchesLit = 0;

    [Header("State Permainan")]
    public bool canMove = false;           // Pemain tidak bisa bergerak saat monolog
    public bool hasTalkedToNPC = false;    // Menyimpan status apakah sudah bicara dengan NPC

    void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);
    }

    /// <summary>
    /// Dipanggil saat satu obor dinyalakan.
    /// </summary>
    public void TorchLit()
    {
        torchesLit++;
        Debug.Log("🔥 Obor dinyalakan: " + torchesLit);

        if (torchesLit >= 5 && pintuKunci != null)
        {
            pintuKunci.CobaBukaPintu();
            Debug.Log("🚪 Semua obor menyala, mencoba membuka pintu...");
        }
    }

    /// <summary>
    /// Dipanggil saat monolog selesai.
    /// </summary>
    public void AktifkanGerakPemain()
    {
        canMove = true;
        Debug.Log("🎮 Gerakan pemain diaktifkan.");
    }

    /// <summary>
    /// Dipanggil setelah dialog dengan NPC selesai.
    /// </summary>
    public void SetTalkedToNPC()
    {
        hasTalkedToNPC = true;
        Debug.Log("✅ Pemain sudah bicara dengan NPC. Obor dapat dinyalakan.");
    }
}
