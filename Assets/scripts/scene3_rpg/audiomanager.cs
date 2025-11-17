using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    public AudioSource audioSource;
    public AudioClip napas;
    public AudioClip bisikanMarah;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void PlaySFX(string nama)
    {
        switch (nama)
        {
            case "napas":
                audioSource.PlayOneShot(napas);
                break;
            case "bisikan_marah":
                audioSource.PlayOneShot(bisikanMarah);
                break;
        }
    }
}
