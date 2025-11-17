using UnityEngine;
using UnityEngine.Rendering.Universal;

[RequireComponent(typeof(AudioSource))]
public class OborKu : MonoBehaviour
{
    private Light2D cahayaObor;
    private AudioSource audioSource;

    [Header("Efek Suara")]
    public AudioClip nyalaSound;

    private bool sudahNyala = false;

    void Start()
    {
        cahayaObor = GetComponent<Light2D>();
        audioSource = GetComponent<AudioSource>();

        if (cahayaObor != null) cahayaObor.enabled = false;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (sudahNyala) return;
        if (!other.CompareTag("Player")) return;

        sudahNyala = true;

        if (cahayaObor != null) cahayaObor.enabled = true;

        if (nyalaSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(nyalaSound);
        }

        Debug.Log("🔥 Obor menyala dan suara dimainkan.");
    }
}
