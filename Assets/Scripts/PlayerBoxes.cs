using UnityEngine;

/// <summary>
/// Manages pizza box attachments on a player (front or top).
/// A player can only hold one pizza box total (per your rule).
/// </summary>
public class PlayerBoxes : MonoBehaviour
{
    [Header("Mount points (assign in Inspector)")]
    public Transform frontMount;
    public Transform topMount;

    // Current attached box references
    private PizzaBoxPickup frontBox = null;
    private PizzaBoxPickup topBox = null;

    /// <summary>True if player holds any pizza box.</summary>
    public bool HasAnyBox => (frontBox != null) || (topBox != null);

    /// <summary>Attach box to player. Returns true on success.</summary>
    public bool AttachBox(PizzaBoxPickup box)
    {
        if (box == null) return false;

        // rule: a player cannot hold a second box
        if (HasAnyBox) return false;

        if (box.slot == PizzaBoxPickup.SlotType.Front)
        {
            if (frontMount == null) return false;
            frontBox = box;
            box.AttachTo(frontMount, Vector3.zero);
            box.SetOwner(this);
            return true;
        }
        else // Top
        {
            if (topMount == null) return false;
            topBox = box;
            box.AttachTo(topMount, Vector3.zero);
            box.SetOwner(this);
            return true;
        }
    }

    /// <summary>Detach and optionally destroy the box in the given slot.</summary>
    public void DetachBox(PizzaBoxPickup.SlotType slot, bool destroy = false)
    {
        if (slot == PizzaBoxPickup.SlotType.Front && frontBox != null)
        {
            var b = frontBox;
            frontBox = null;
            b.DetachFromPlayer();
            b.SetOwner(null);
            if (destroy) Destroy(b.gameObject);
        }
        else if (slot == PizzaBoxPickup.SlotType.Top && topBox != null)
        {
            var b = topBox;
            topBox = null;
            b.DetachFromPlayer();
            b.SetOwner(null);
            if (destroy) Destroy(b.gameObject);
        }
    }

    /// <summary>Return world position of the box in a slot or zero if none.</summary>
    public Vector2? GetBoxWorldPosition(PizzaBoxPickup.SlotType slot)
    {
        if (slot == PizzaBoxPickup.SlotType.Front && frontBox != null) return frontBox.transform.position;
        if (slot == PizzaBoxPickup.SlotType.Top && topBox != null) return topBox.transform.position;
        return null;
    }

    /// <summary>Return whether player has a box in the specific slot.</summary>
    public bool HasBoxInSlot(PizzaBoxPickup.SlotType slot)
    {
        if (slot == PizzaBoxPickup.SlotType.Front) return frontBox != null;
        return topBox != null;
    }

    /// <summary>Used by Laser to destroy a blocking box.</summary>
    public void DestroyBoxInSlot(PizzaBoxPickup.SlotType slot)
    {
        DetachBox(slot, true);
    }
}
