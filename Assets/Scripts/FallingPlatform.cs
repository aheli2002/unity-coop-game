using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class FallingPlatform : MonoBehaviour
{
    public float waitBeforeFall = 0.8f;        // seconds before platform falls after stepping
    public bool destroyAfterFall = false;      // optional: destroy after it falls
    public float destroyDelay = 3f;

    Rigidbody2D rb;
    bool triggered = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        // kinematic initially (set in inspector). We'll switch to Dynamic to let it fall.
    }

    private void OnCollisionEnter2D(Collision2D col)
    {
        if (triggered) return;

        // Check player or anything else with a Rigidbody2D - you can add layer checks here
        if (col.collider.attachedRigidbody != null)
        {
            // optional: only trigger for players or boxes:
            // if (!col.collider.CompareTag("Player") && !col.collider.CompareTag("Box")) return;

            triggered = true;
            StartCoroutine(FallRoutine());
        }
    }

    IEnumerator FallRoutine()
    {
        // optional: play "shake" animation here via Animator
        yield return new WaitForSeconds(waitBeforeFall);

        rb.bodyType = RigidbodyType2D.Dynamic; // now physics and gravity affect it
        rb.simulated = true;

        if (destroyAfterFall)
        {
            yield return new WaitForSeconds(destroyDelay);
            Destroy(gameObject);
        }
    }
}
