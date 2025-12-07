using UnityEngine;

public class ConeController : MonoBehaviour
{
    public string doorID; // Must match the key's keyID in KeyItem
    public Animator animator; // Assign in Inspector

    private bool isOpen = false;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isOpen) return;

        PlayerController player = collision.gameObject.GetComponent<PlayerController>();

        if (player != null && player.hasKey && player.heldKeyID == doorID)
        {
            OpenDoor();
        }
    }

    private void OpenDoor()
    {
        isOpen = true;

        if (animator != null)
        {
            // ✅ Use bool instead of trigger since your parameter is "isOpen"
            animator.SetBool("isOpen", true);
        }

        // ❌ Removed collider disabling since you want it to stay
    }
}
