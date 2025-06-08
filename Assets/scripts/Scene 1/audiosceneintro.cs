using UnityEngine;

public class AudioSceneIntro : MonoBehaviour
{
    public AudioSource sfxWhoosh;
    public AudioSource bgmMusic;

    void Start()
    {
        // Mainkan Whoosh dulu
        sfxWhoosh.Play();

        // Mulai BGM setelah durasi SFX selesai
        Invoke("PlayBGM", sfxWhoosh.clip.length);
    }

    void PlayBGM()
    {
        if (bgmMusic != null)
            bgmMusic.Play();
    }
}
