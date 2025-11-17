using UnityEngine;

public class CameraShake : MonoBehaviour
{
    public static CameraShake Instance;
    public cameramovement cameraFollow;  // <- pastikan class ini bener ya!

    void Start()
{
    Debug.Log("🧪 TEST: CameraShake.Start dijalankan!");
    Shake(0.5f, 0.5f);  // getaran test saat scene baru dimulai
}


    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    public void Shake(float magnitude = 0.15f, float duration = 0.25f)
    {
        Debug.Log($"📣 Shake triggered: mag={magnitude}, dur={duration}");
        if (cameraFollow != null)
            cameraFollow.ApplyShake(magnitude, duration, 80f);
        else
            Debug.LogWarning("⚠️ cameraFollow belum di-assign ke CameraShake!");
    }
}
