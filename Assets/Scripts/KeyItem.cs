using UnityEngine;

public class KeyItem : MonoBehaviour
{
    public string keyID = "YellowKey";   // give each key a unique ID
    public bool autoAttach = true;       // will auto attach on pickup

    private bool picked = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (picked) return;

        PlayerController p = other.GetComponent<PlayerController>();
        if (p != null)
        {
            picked = true;
            p.PickupKey(this); // player will handle attaching
        }
    }

    public void AttachTo(Transform parent, Vector3 localPos)
    {
        // visually attach
        transform.SetParent(parent, worldPositionStays: false);
        transform.localPosition = localPos;

        // disable physics/collider:
        var col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;
    }

    public void DetachFromPlayer()
    {
        transform.SetParent(null);
        var col = GetComponent<Collider2D>();
        if (col != null) col.enabled = true;
    }
}
