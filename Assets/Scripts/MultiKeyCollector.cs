using System.Collections.Generic;
//using System.Diagnostics;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class MultiKeyCollector : MonoBehaviour
{
    [Tooltip("List of key IDs the player is currently holding.")]
    public List<string> heldKeyIDs = new List<string>();

    [Tooltip("Tag used for key objects in the scene.")]
    public string keyTag = "Key"; // Make sure all key objects have this tag

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Only interact with objects tagged as keys
        if (!other.CompareTag(keyTag))
            return;

        KeyItem key = other.GetComponent<KeyItem>();
        if (key == null)
            return;

        // Add key to player's held list if not already present
        if (!heldKeyIDs.Contains(key.keyID))
        {
            heldKeyIDs.Add(key.keyID);
            Debug.Log($"{gameObject.name}: Collected key {key.keyID}");

            // Optionally attach the key to player visually
            key.AttachTo(transform, new Vector3(0, 0.6f, 0));

            // Disable key object so it can't be picked up again
            Collider2D keyCollider = other.GetComponent<Collider2D>();
            if (keyCollider != null)
                keyCollider.enabled = false;

            Rigidbody2D rb = other.GetComponent<Rigidbody2D>();
            if (rb != null)
                rb.simulated = false;
        }
    }

    /// <summary>
    /// Check if player is holding a specific key.
    /// </summary>
    public bool HasKey(string keyID)
    {
        return heldKeyIDs.Contains(keyID);
    }

    /// <summary>
    /// Check if player is holding all keys in a list.
    /// </summary>
    public bool HasAllKeys(List<string> keyIDs)
    {
        foreach (string key in keyIDs)
        {
            if (!heldKeyIDs.Contains(key))
                return false;
        }
        return true;
    }

    /// <summary>
    /// Remove a key from player's held keys (for delivery, optional).
    /// </summary>
    public void RemoveKey(string keyID)
    {
        if (heldKeyIDs.Contains(keyID))
        {
            heldKeyIDs.Remove(keyID);
            Debug.Log($"{gameObject.name}: Delivered key {keyID}");
        }
    }
}
