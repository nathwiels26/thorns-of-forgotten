using UnityEngine;

/// <summary>Singleton pemutar SFX horor untuk lentera.</summary>
public class LenteraSFXManager : MonoBehaviour
{
    public static LenteraSFXManager Instance;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip[] sfxHororClips;   // Isi 4 klip: pasangan 1-2, 3-4, dst.

    void Awake()
    {
        if (Instance == null) Instance = this;
        else { Destroy(gameObject); return; }
    }

    /// <summary>Memutar SFX acak (fallback).</summary>
    public void PlayRandomScare() => PlayScareByIndex(Random.Range(0, sfxHororClips.Length));

    /// <summary>Memutar klip horor tertentu.</summary>
    public void PlayScareByIndex(int index)
    {
        if (audioSource == null || sfxHororClips.Length == 0) return;
        if (index < 0 || index >= sfxHororClips.Length) { PlayRandomScare(); return; }

        audioSource.clip = sfxHororClips[index];
        audioSource.Play();
    }
}
