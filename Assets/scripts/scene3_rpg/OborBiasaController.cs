using UnityEngine;
using UnityEngine.Rendering.Universal;

public class OborBiasaController : MonoBehaviour
{
    [Header("Referensi")]
    public Light2D oborLight;
    public SpriteRenderer apiSprite;

    [Header("Audio")]
    public AudioSource audioSource; // bisa di-drag
    public AudioClip sfxNyala;

    private bool sudahMenyala = false;

    void Start()
    {
        if (oborLight != null) oborLight.enabled = false;
        if (apiSprite != null) apiSprite.enabled = false;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!sudahMenyala && other.CompareTag("Player"))
        {
            NyalakanObor();
        }
    }

    void NyalakanObor()
    {
        sudahMenyala = true;

        if (oborLight != null) oborLight.enabled = true;
        if (apiSprite != null) apiSprite.enabled = true;

        // Mainkan suara dari AudioSource
        if (audioSource != null && sfxNyala != null)
        {
            audioSource.PlayOneShot(sfxNyala);
        }
    }
}
