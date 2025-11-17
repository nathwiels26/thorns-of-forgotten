using UnityEngine;
using UnityEngine.SceneManagement;

public class PintuTriggerGantiScene : MonoBehaviour
{
    [Header("Nama Scene Tujuan")]
    public string namaSceneBerikutnya = "Scene2_RPG";

    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("🟡 [Trigger] Sesuatu masuk: " + other.name);

        if (!other.CompareTag("Player"))
        {
            Debug.LogWarning("❌ [Trigger] Yang masuk bukan Player. TAG: " + other.tag);
            return;
        }

        Debug.Log("✅ [Trigger] Player terdeteksi. Coba pindah ke scene: " + namaSceneBerikutnya);

        // Apakah scene tujuan valid?
        if (!Application.CanStreamedLevelBeLoaded(namaSceneBerikutnya))
        {
            Debug.LogError("🚫 Scene tidak ditemukan atau belum dimasukkan ke Build Settings: " + namaSceneBerikutnya);
            return;
        }

        // Ganti scene
        SceneManager.LoadScene(namaSceneBerikutnya);
    }
}
