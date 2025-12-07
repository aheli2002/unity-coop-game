//using System.Diagnostics;
using UnityEngine;

/// <summary>
/// Pizza pickup that expects two colliders on the same GameObject:
///  - one non-trigger (solid) collider used for beam blocking (leave enabled)
///  - one trigger collider (IsTrigger = true) used for pickup detection
/// The script looks for a trigger collider on Awake and uses that for pickups.
/// </summary>
public class PizzaBoxPickup : MonoBehaviour
{
    public enum SlotType { Front, Top }

    [Header("Which slot this box occupies on a player")]
    public SlotType slot = SlotType.Front;

    private bool picked = false;
    private PlayerBoxes owner = null;

    // We auto-find colliders on Awake:
    private Collider2D triggerCol;  // the pickup trigger (IsTrigger == true)
    private Collider2D solidCol;    // the blocking collider (IsTrigger == false)

    void Awake()
    {
        // Find colliders on this GameObject
        Collider2D[] cols = GetComponents<Collider2D>();
        foreach (var c in cols)
        {
            if (c.isTrigger)
            {
                triggerCol = c;
            }
            else
            {
                solidCol = c;
            }
        }

        // Safety checks / helpful messages
        if (triggerCol == null)
        {
            Debug.LogWarning($"[PizzaBoxPickup] No trigger collider found on '{gameObject.name}'. Add a Collider2D with IsTrigger = true on the same GameObject.");
        }

        if (solidCol == null)
        {
            Debug.LogWarning($"[PizzaBoxPickup] No solid collider found on '{gameObject.name}'. Add a Collider2D with IsTrigger = false on the same GameObject (used for blocking lasers).");
        }

        // Ensure the trigger collider is actually a trigger
        if (triggerCol != null && !triggerCol.isTrigger)
        {
            Debug.LogWarning($"[PizzaBoxPickup] The pickup collider found on '{gameObject.name}' is not set to IsTrigger = true. Setting it now.");
            triggerCol.isTrigger = true;
        }
    }

    // This method must be on the same GameObject that owns the trigger collider.
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (picked) return;

        // Debug log for testing
        Debug.Log($"[PizzaBoxPickup] OnTriggerEnter2D: '{other.gameObject.name}' hit {gameObject.name}");

        var pBoxes = other.GetComponent<PlayerBoxes>();
        if (pBoxes != null)
        {
            // Player cannot pick up if already has any box
            if (!pBoxes.HasAnyBox)
            {
                bool ok = pBoxes.AttachBox(this);
                if (ok)
                {
                    picked = true;
                    owner = pBoxes;
                    // disable only the pickup trigger so the player can't pick it again
                    if (triggerCol != null) triggerCol.enabled = false;

                    Debug.Log($"[PizzaBoxPickup] {gameObject.name} picked by {pBoxes.gameObject.name}");
                }
                else
                {
                    Debug.Log($"[PizzaBoxPickup] AttachBox returned false (player already has a box?)");
                }
            }
            else
            {
                Debug.Log($"[PizzaBoxPickup] Player {pBoxes.gameObject.name} already has a box; cannot pick up {gameObject.name}");
            }
        }
    }

    /// <summary>Visually attach to a player mount point (called from PlayerBoxes.AttachBox).</summary>
    public void AttachTo(Transform parent, Vector3 localPos)
    {
        transform.SetParent(parent, worldPositionStays: false);
        transform.localPosition = localPos;

        // keep the solid collider enabled so lasers still detect it
        if (solidCol != null) solidCol.enabled = true;

        // disable only the trigger collider so it can't be re-picked
        if (triggerCol != null) triggerCol.enabled = false;
    }

    /// <summary>Detach from player (puts object in world root).</summary>
    public void DetachFromPlayer()
    {
        transform.SetParent(null);

        // re-enable pickup trigger so it can be picked again if you want
        if (triggerCol != null) triggerCol.enabled = true;
    }

    /// <summary>Used by PlayerBoxes to set owner ref</summary>
    public void SetOwner(PlayerBoxes p)
    {
        owner = p;
    }
}
