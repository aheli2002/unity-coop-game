using System.Collections.Generic;
//using System.Diagnostics;
using UnityEngine;

public class MultipleKeyDoor : MonoBehaviour
{
    [Tooltip("List of key IDs required to open this door.")]
    public List<string> requiredKeyIDs = new List<string>();

    [Tooltip("Animator for the door animation.")]
    public Animator animator; // Assign in Inspector

    private bool isOpen = false;

    // Tracks all keys that have been delivered (from both players)
    private HashSet<string> collectedKeys = new HashSet<string>();

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isOpen) return;

        // Get AutoKeyCollector from whoever touched the door
        AutoKeyCollector keyCollector = collision.gameObject.GetComponent<AutoKeyCollector>();

        if (keyCollector != null)
        {
            // Add that player's keys to the global collected set
            foreach (string keyID in keyCollector.collectedKeys)
            {
                collectedKeys.Add(keyID);
            }

            // Check if all required keys are now collected
            if (HasAllKeys())
            {
                OpenDoor();
            }
        }
    }

    private bool HasAllKeys()
    {
        foreach (string requiredKey in requiredKeyIDs)
        {
            if (!collectedKeys.Contains(requiredKey))
                return false;
        }
        return true;
    }

    private void OpenDoor()
    {
        isOpen = true;

        if (animator != null)
        {
            animator.SetBool("isOpen", true);
        }

        Debug.Log("Door opened! All required keys collected from both players.");
    }
}
