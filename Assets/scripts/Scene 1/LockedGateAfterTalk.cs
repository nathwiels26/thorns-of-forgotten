using UnityEngine;

public class LockedGateAfterTalk : MonoBehaviour
{
    public Sprite openGateSprite;
    private bool isOpen = false;
    private SpriteRenderer spriteRenderer;
    private Collider2D gateCollider;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        gateCollider = GetComponent<Collider2D>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!isOpen && other.CompareTag("Player"))
        {
            if (GameManager.instance != null && GameManager.instance.hasTalkedToNPC)
            {
                Debug.Log("✅ Pagar terbuka setelah bicara dengan NPC!");
                spriteRenderer.sprite = openGateSprite;
                gateCollider.enabled = false;
                isOpen = true;
            }
            else
            {
                Debug.Log("🚫 Kamu belum bicara dengan NPC!");
            }
        }
    }
}
