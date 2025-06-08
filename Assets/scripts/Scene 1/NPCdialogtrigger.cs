using UnityEngine;
using TMPro;

public class NPCDialogTrigger : MonoBehaviour
{
    public GameObject dialogPanel; // drag Panel di sini
    public TextMeshProUGUI dialogText; // drag TMP Text di sini
    [TextArea(3, 5)] public string[] dialogLines;

    private int currentLine = 0;
    private bool playerInRange = false;
    private bool isDialogActive = false;

    void Update()
    {
        if (playerInRange && Input.GetKeyDown(KeyCode.E))
        {
            if (!isDialogActive)
            {
                dialogPanel.SetActive(true);
                dialogText.text = dialogLines[currentLine];
                isDialogActive = true;
            }
            else
            {
                currentLine++;

                if (currentLine < dialogLines.Length)
                {
                    dialogText.text = dialogLines[currentLine];
                }
                else
                {
                    dialogPanel.SetActive(false);
                    isDialogActive = false;
                    currentLine = 0;

                    // Tandai bahwa player sudah bicara dengan NPC
                    GameManager.instance.TalkToNPC();
                }
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;

            if (isDialogActive)
            {
                dialogPanel.SetActive(false);
                isDialogActive = false;
                currentLine = 0;
            }
        }
    }
}
