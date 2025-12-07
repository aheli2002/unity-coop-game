//using System.Diagnostics;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class Mug : MonoBehaviour
{
    [Header("Key settings")]
    public string mugKeyID = "MugOfCoffee";   // key id the mug becomes when filled

    [HideInInspector] public bool isFilled = false;

    private KeyItem keyItem;
    private Collider2D col;

    void Awake()
    {
        // ensure collider exists
        col = GetComponent<Collider2D>();
        if (col == null)
        {
            col = gameObject.AddComponent<BoxCollider2D>();
            col.isTrigger = true;
        }
        col.enabled = false; // disabled until filled

        // ensure KeyItem exists but keep disabled until filled
        keyItem = GetComponent<KeyItem>();
        if (keyItem == null)
            keyItem = gameObject.AddComponent<KeyItem>();

        keyItem.keyID = mugKeyID;
        keyItem.autoAttach = true;
        keyItem.enabled = false;
    }

    public void Fill()
    {
        if (isFilled) return;
        isFilled = true;

        // enable pickup
        keyItem.enabled = true;
        col.enabled = true;

        Debug.Log("Mug is now filled and pickable!");
    }
}
