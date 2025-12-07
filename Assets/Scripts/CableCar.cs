//using System.Diagnostics;
using UnityEngine;

public class CableCar : MonoBehaviour
{
    [Header("Movement")]
    public Transform startPoint;
    public Transform endPoint;
    public float speed = 2f;

    [Header("Key Requirement")]
    public string requiredKeyID = "YellowKey";  // set in Inspector

    private bool player1Inside = false;
    private bool player2Inside = false;
    private bool moving = false;

    private PlayerController player1Controller;
    private PlayerController player2Controller;

    void Update()
    {
        if (moving)
        {
            transform.position = Vector2.MoveTowards(transform.position, endPoint.position, speed * Time.deltaTime);

            if (Vector2.Distance(transform.position, endPoint.position) < 0.05f)
            {
                moving = false;
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player1"))
        {
            player1Inside = true;
            player1Controller = collision.GetComponent<PlayerController>();
            collision.transform.SetParent(transform); // stick to cable car
        }

        if (collision.CompareTag("Player2"))
        {
            player2Inside = true;
            player2Controller = collision.GetComponent<PlayerController>();
            collision.transform.SetParent(transform);
        }

        TryStartMoving();
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (!gameObject.activeInHierarchy) return; // ✅ Prevent coroutine error if object is inactive

        if (collision.CompareTag("Player1"))
        {
            player1Inside = false;
            StartCoroutine(DetachAfterFrame(collision.transform));
            player1Controller = null;
        }

        if (collision.CompareTag("Player2"))
        {
            player2Inside = false;
            StartCoroutine(DetachAfterFrame(collision.transform));
            player2Controller = null;
        }
    }

    // ✅ Fix: safely detach next frame, avoiding Unity error
    private System.Collections.IEnumerator DetachAfterFrame(Transform t)
    {
        yield return null; // wait 1 frame
        if (t != null) t.SetParent(null);
    }

    private void TryStartMoving()
    {
        if (player1Inside && player2Inside)
        {
            bool player1HasKey = (player1Controller != null && player1Controller.hasKey && player1Controller.heldKeyID == requiredKeyID);
            bool player2HasKey = (player2Controller != null && player2Controller.hasKey && player2Controller.heldKeyID == requiredKeyID);

            if (player1HasKey || player2HasKey)
            {
                moving = true;
            }
            else
            {
                Debug.Log("Cable Car: Both players are inside, but nobody has the required key!");
            }
        }
    }
}
