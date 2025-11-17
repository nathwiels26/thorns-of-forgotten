using System.Collections;
using UnityEngine;

public class cameramovement : MonoBehaviour
{
    [Header("Follow")]
    public Transform target;
    public Transform Target => target; // Tambahan agar bisa diakses dari luar
    [Range(0.01f, 1f)] public float smoothSpeed = 0.15f;
    public Vector3 offset = Vector3.zero;

    [Header("Shake Default")]
    public float defaultMagnitude = 0.25f;
    public float defaultDuration = 0.35f;
    public float defaultFrequency = 100f;
    public bool testShakeOnStart = false;

    // ───────────────────────────────────
    Vector3 shakeOffset = Vector3.zero;
    Vector3 prevShake = Vector3.zero;
    float fixedZ = -10f;
    float rotStrength = 2.5f; // derajat putar maksimum

    void Start()
    {
        if (testShakeOnStart)
            ApplyShake(defaultMagnitude, defaultDuration, defaultFrequency);
    }

    void LateUpdate()
    {
        if (target == null) return;

        // 1️⃣ IKUTI PLAYER (tanpa shake)
        Vector3 desired = target.position + offset;
        Vector3 smoothed = Vector3.Lerp(transform.position - prevShake, desired, smoothSpeed);

        // 2️⃣ TERAPKAN SHAKE (tanpa dilerping)
        transform.position = new Vector3(smoothed.x, smoothed.y, fixedZ) + shakeOffset;
        prevShake = shakeOffset;

        // opsional rotasi kecil
        transform.rotation = Quaternion.Euler(0, 0, shakeOffset.x * rotStrength);
    }

    // ───────────────────────────────────
    public void ApplyShake(float magnitude = -1f, float duration = -1f, float frequency = -1f)
    {
        if (magnitude <= 0) magnitude = defaultMagnitude;
        if (duration <= 0) duration = defaultDuration;
        if (frequency <= 0) frequency = defaultFrequency;

        StopAllCoroutines();
        StartCoroutine(DoShake(magnitude, duration, frequency));
    }

    IEnumerator DoShake(float mag, float dur, float freq)
    {
        float elapsed = 0f;
        while (elapsed < dur)
        {
            float damper = 1f - (elapsed / dur);
            damper *= damper;

            float x = (Mathf.PerlinNoise(Time.time * freq, 0) - .5f) * 2f;
            float y = (Mathf.PerlinNoise(0, Time.time * freq) - .5f) * 2f;
            x += (Random.value - .5f) * .4f;
            y += (Random.value - .5f) * .4f;

            shakeOffset = new Vector3(x, y, 0) * mag * damper;

            elapsed += Time.deltaTime;
            yield return null;
        }

        shakeOffset = Vector3.zero;
    }
}
