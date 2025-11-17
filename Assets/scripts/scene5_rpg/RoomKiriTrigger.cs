using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class RoomKiriTrigger : MonoBehaviour
{
    [Tooltip("Drag GameObject yang memiliki RoomKiriManager")]
    public RoomKiriManager roomManager;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            roomManager.StartSequence();
            // kita tidak butuh trigger ini lagi setelah dipakai
            gameObject.SetActive(false);
        }
    }
}
