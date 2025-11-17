using UnityEngine;
using TMPro;

public class NPCTrigger : MonoBehaviour
{
    [Header("UI Dialog")]
    public GameObject dialogUI;
    public TextMeshProUGUI dialogText;

    [Header("Prompt Interaksi")]
    public GameObject interactPrompt;

    [Header("Isi Dialog")]
    [TextArea(2,5)]
    public string[] dialogLines;

    int     dialogIndex  = 0;
    bool    playerInRange, isDialogActive, hasTalked;

    void Start()
    {
        if (dialogUI       != null) dialogUI.SetActive(false);
        if (interactPrompt != null) interactPrompt.SetActive(false);
    }

    void Update()
    {
        if (playerInRange && Input.GetKeyDown(KeyCode.E))
        {
            if (!isDialogActive && !hasTalked) StartDialog();
            else if (isDialogActive)           ContinueDialog();
        }
    }

    void StartDialog()
    {
        if (interactPrompt != null) interactPrompt.SetActive(false);

        dialogIndex    = 0;
        isDialogActive = true;
        dialogUI.SetActive(true);
        dialogText.text = dialogLines[dialogIndex];
    }

    void ContinueDialog()
    {
        dialogIndex++;
        if (dialogIndex < dialogLines.Length) dialogText.text = dialogLines[dialogIndex];
        else EndDialog();
    }

    void EndDialog()
    {
        dialogUI.SetActive(false);
        isDialogActive = false;
        hasTalked      = true;

        GameManager2.instance?.SetTalkedToNPC();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !hasTalked)
        {
            playerInRange = true;
            if (interactPrompt != null) interactPrompt.SetActive(true);
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            if (interactPrompt != null) interactPrompt.SetActive(false);
            if (dialogUI       != null) dialogUI.SetActive(false);
            isDialogActive = false;
        }
    }
}
