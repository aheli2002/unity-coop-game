using UnityEngine;
using System.Collections;
//using System.Diagnostics;

public class CupStation : MonoBehaviour
{
    [Header("Which keyIDs count as mug/milk")]
    public string mugKeyID = "MugOfCoffee";
    public string milkKeyID = "Milk";

    [Header("Final key reference (place in scene & disable renderer/collider initially)")]
    public GameObject finalKeyObject;   // assign your hidden key in the scene
    public float delaySeconds = 15f;    // wait time before key appears

    private bool hasMug = false;
    private bool hasMilk = false;
    private bool assembling = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player1") && !other.CompareTag("Player2"))
            return;

        PlayerController player = other.GetComponent<PlayerController>();
        if (player == null || !player.hasKey) return;

        // check if player is holding one of the needed items
        if (!hasMug && player.heldKeyID == mugKeyID)
        {
            hasMug = true;
            Debug.Log("CupStation: Mug delivered!");
        }

        if (!hasMilk && player.heldKeyID == milkKeyID)
        {
            hasMilk = true;
            Debug.Log("CupStation: Milk delivered!");
        }

        TryAssembleCup();
    }

    private void TryAssembleCup()
    {
        if (assembling) return;

        if (hasMug && hasMilk)
        {
            assembling = true;
            Debug.Log("CupStation: Both items delivered! Starting assembly...");
            StartCoroutine(WaitThenRevealKey());
        }
    }

    private IEnumerator WaitThenRevealKey()
    {
        Debug.Log($"CupStation: Waiting {delaySeconds} seconds before revealing final key...");
        yield return new WaitForSeconds(delaySeconds);

        if (finalKeyObject != null)
        {
            finalKeyObject.SetActive(true);

            // Ensure SpriteRenderer and Collider2D are enabled
            SpriteRenderer sr = finalKeyObject.GetComponent<SpriteRenderer>();
            if (sr != null) sr.enabled = true;

            Collider2D col = finalKeyObject.GetComponent<Collider2D>();
            if (col != null) col.enabled = true;

            Debug.Log("CupStation: Final key is now visible and pickable!");
        }
        else
        {
            Debug.LogWarning("CupStation: Final key object not assigned in inspector!");
        }
    }
}
