using System.Collections.Generic;
//using System.Diagnostics;
using UnityEngine;

public class AutoKeyCollector : MonoBehaviour
{
    [Tooltip("List of key IDs this player currently has.")]
    public List<string> collectedKeys = new List<string>();

    [Tooltip("Tag used for key objects in the scene.")]
    public string keyTag = "Key"; // Make sure all keys have this tag

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Only trigger for objects tagged as keys
        if (other.CompareTag(keyTag))
        {
            KeyItem key = other.GetComponent<KeyItem>();
            if (key != null)
            {
                AddKey(key.keyID);

                // Visually attach the key to player (optional)
                key.AttachTo(transform, new Vector3(0, 0.6f, 0));

                // Disable the key collider so it can't be collected again
                Collider2D keyCollider = other.GetComponent<Collider2D>();
                if (keyCollider != null) keyCollider.enabled = false;

                // Optionally, disable physics so it doesn't fall
                Rigidbody2D rb = other.GetComponent<Rigidbody2D>();
                if (rb != null) rb.simulated = false;
            }
        }
    }

    private void AddKey(string keyID)
    {
        if (!collectedKeys.Contains(keyID))
        {
            collectedKeys.Add(keyID);
            Debug.Log($"Collected key: {keyID}");
        }
    }

    // Check if player has all required keys
    public bool HasAllKeys(List<string> requiredKeys)
    {
        foreach (string reqKey in requiredKeys)
        {
            if (!collectedKeys.Contains(reqKey))
                return false;
        }
        return true;
    }
}
