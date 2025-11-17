using UnityEngine;

public class PuzzleEntryTrigger : MonoBehaviour
{
    [Header("Referensi Objek")]
    public GameObject pressEText;          // drag teks "Press E" ke sini
    public MusicMemoryManager manager;     // drag MusicMemoryManager

    private bool playerInside = false;

    void Start()
    {
        // Sembunyikan teks "Press E" saat scene dimulai
        if (pressEText != null)
            pressEText.SetActive(false);
    }

    void OnTriggerEnter2D(Collider2D col)
    {
        if (col.CompareTag("Player") && pressEText != null)
        {
            pressEText.SetActive(true);
            playerInside = true;
        }
    }

    void OnTriggerExit2D(Collider2D col)
    {
        if (col.CompareTag("Player") && pressEText != null)
        {
            pressEText.SetActive(false);
            playerInside = false;
        }
    }

    void Update()
    {
        if (playerInside && Input.GetKeyDown(KeyCode.E))
        {
            if (pressEText != null)
                pressEText.SetActive(false);

            if (manager != null)
                manager.StartPuzzle(); // Mulai puzzle

            gameObject.SetActive(false); // Trigger hanya sekali
        }
    }
}
