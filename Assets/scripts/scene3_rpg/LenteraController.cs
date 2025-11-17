using UnityEngine;
using UnityEngine.Rendering.Universal;

/// <summary>
/// Lentera menyala otomatis saat pemain menyentuhnya.
/// Pasangan menyala bersamaan dan SFX horor dimainkan hanya sekali.
/// </summary>
public class LenteraController : MonoBehaviour
{
    [Header("Komponen Lentera")]
    public Light2D lenteraLight;
    public SpriteRenderer apiSprite;

    [Header("Pengaturan Pasangan")]
    public LenteraController partnerLentera;   // Drag pasangan di inspector
    [Tooltip("Index klip SFX di LenteraSFXManager (0 = pasangan 1-2, 1 = 3-4, dst.)")]
    public int sfxPairIndex = -1;              // -1 artinya TIDAK ADA SFX

    private bool sudahMenyala = false;
    private bool sfxSudahDiputar = false;

    void Start()
    {
        lenteraLight.enabled = false;
        apiSprite.enabled = false;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!sudahMenyala && other.CompareTag("Player"))
        {
            Debug.Log($"[LENTERA] Player menyentuh {gameObject.name}");
            NyalakanPasangan();
        }
    }

    /******** INTI MEKANIK PASANGAN ********/
    void NyalakanPasangan()
    {
        // 1. Nyalakan diri sendiri
        Debug.Log($"[LENTERA] Menyalakan {gameObject.name}");
        NyalakanSendiri();

        // 2. Nyalakan pasangan jika ada
        if (partnerLentera != null && !partnerLentera.sudahMenyala)
        {
            Debug.Log($"[LENTERA] Menyalakan pasangan {partnerLentera.gameObject.name}");
            partnerLentera.NyalakanSendiri();
        }

        // 3. Aktifkan efek build-up horror
        Debug.Log($"[LENTERA] Memanggil LenteraEffectTrigger pada pasangan index {GetComponent<LenteraEffectTrigger>()?.pasanganIndex}");
        GetComponent<LenteraEffectTrigger>()?.AktifkanEfek();
        partnerLentera?.GetComponent<LenteraEffectTrigger>()?.AktifkanEfek();

        // 4. Mainkan SFX (jika ada)
        if (!sfxSudahDiputar && sfxPairIndex >= 0)
        {
            Debug.Log($"[LENTERA] Memutar SFX pairIndex = {sfxPairIndex}");
            LenteraSFXManager.Instance.PlayScareByIndex(sfxPairIndex);
            sfxSudahDiputar = true;

            if (partnerLentera != null)
                partnerLentera.sfxSudahDiputar = true;
        }

        // 5. Laporkan ke GameManager
        Debug.Log("[LENTERA] Melaporkan ke GameManager3");
        GameManager3.Instance.LenteraTelahMenyala();
        if (partnerLentera != null && partnerLentera != this)
            GameManager3.Instance.LenteraTelahMenyala();
    }

    void NyalakanSendiri()
    {
        lenteraLight.enabled = true;
        apiSprite.enabled = true;
        sudahMenyala = true;
    }
    
    public void MatikanSementara()
{
    if (sudahMenyala)
    {
        lenteraLight.enabled = false;
        apiSprite.enabled = false;
    }
}

public void NyalakanKembali()
{
    if (sudahMenyala)
    {
        lenteraLight.enabled = true;
        apiSprite.enabled = true;
    }
}

}
