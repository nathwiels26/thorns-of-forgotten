using UnityEngine;

public class GameManager4 : MonoBehaviour
{
    public static GameManager4 Instance;

    /*───────────────────
     *  STATUS ITEM
     *──────────────────*/
    [Header("Status Item • Diambil")]
    public bool sudahAmbilPedang  = false;
    public bool sudahAmbilKalung = false;

    [Header("Status Item • Disetor")]
    public bool sudahSetorPedang  = false;
    public bool sudahSetorKalung = false;

    [Header("Objek Setelah Lengkap (Opsional)")]
    public GameObject onSemuaItemDisetor; // Misal: efek global atau altar glow

    /*───────────────────
     *  Singleton
     *──────────────────*/
    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    /*───────────────────
     *  ITEM DIAMBIL
     *──────────────────*/
    public void PedangDiambil()
    {
        sudahAmbilPedang = true;
        Debug.Log("✅ Pedang sudah diambil");
    }

    public void KalungDiambil()
    {
        sudahAmbilKalung = true;
        Debug.Log("✅ Kalung sudah diambil");
    }

    /*───────────────────
     *  ITEM DISETOR
     *──────────────────*/
    public void SetorPedang()
    {
        if (!sudahAmbilPedang)
        {
            Debug.LogWarning("⚠️ Pedang belum diambil, tidak bisa setor.");
            return;
        }
        if (sudahSetorPedang) return;

        sudahSetorPedang = true;
        Debug.Log("🔰 Pedang disetor ke altar");
        CekSetoranLengkap();
    }

    public void SetorKalung()
    {
        if (!sudahAmbilKalung)
        {
            Debug.LogWarning("⚠️ Kalung belum diambil, tidak bisa setor.");
            return;
        }
        if (sudahSetorKalung) return;

        sudahSetorKalung = true;
        Debug.Log("🔰 Kalung disetor ke altar");
        CekSetoranLengkap();
    }

    /*───────────────────
     *  CEK LENGKAP SETOR
     *──────────────────*/
    void CekSetoranLengkap()
    {
        if (sudahSetorPedang && sudahSetorKalung)
        {
            Debug.Log("🎉 Semua item sudah disetor. Ritual lengkap!");

            if (onSemuaItemDisetor != null)
                onSemuaItemDisetor.SetActive(true); // contoh: nyalakan efek global
        }
    }

    /*───────────────────
     *  UTILITAS
     *──────────────────*/
    public bool SemuaItemDisetor() => sudahSetorPedang && sudahSetorKalung;

    public void ResetSemuaStatus()
    {
        sudahAmbilPedang  = false;
        sudahAmbilKalung  = false;
        sudahSetorPedang  = false;
        sudahSetorKalung  = false;
        Debug.Log("🔄 Semua status item di-reset.");
    }
}
