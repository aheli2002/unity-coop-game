using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class KillZone : MonoBehaviour
{
    [Tooltip("Optional short delay before restarting (seconds).")]
    public float restartDelay = 0.2f;

    // Prevent multiple triggers while restarting
    private bool restarting = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (restarting) return;

        // Accept common player tag names so this works whether you use "Player", "Player1", or "Player2"
        if (other.CompareTag("Player") || other.CompareTag("Player1") || other.CompareTag("Player2"))
        {
            // Optional: disable player controls here if necessary (e.g. other.GetComponent<PlayerController>()?.enabled = false;)

            // Start restart coroutine so you can play a sound/animation if desired
            StartCoroutine(RestartAfterDelay());
            restarting = true;
        }
    }

    private IEnumerator RestartAfterDelay()
    {
        if (restartDelay > 0f)
            yield return new WaitForSeconds(restartDelay);

        // Reload current scene by buildIndex (safe for builds)
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // Debug: draw the collider area in Scene view
    private void OnDrawGizmosSelected()
    {
        BoxCollider2D bc = GetComponent<BoxCollider2D>();
        if (bc != null)
        {
            Gizmos.color = new Color(1f, 0f, 0f, 0.25f);
            Vector3 pos = transform.position + (Vector3)bc.offset;
            Vector3 size = new Vector3(bc.size.x * transform.lossyScale.x, bc.size.y * transform.lossyScale.y, 0.1f);
            Gizmos.DrawCube(pos, size);
        }
    }
}
