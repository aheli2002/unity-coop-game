//using System.Diagnostics;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class HeartTrigger : MonoBehaviour
{
    [Tooltip("Assign the Letter GameObject (can be inactive in the scene).")]
    public GameObject letter;

    void Start()
    {
        if (letter == null)
            Debug.LogWarning("[HeartTrigger] Letter reference not set on " + gameObject.name);

        // Ensure letter is hidden at scene start (safe even if you already unchecked it in Inspector)
        if (letter != null)
            letter.SetActive(false);
    }

    // Trigger-based detection (2D)
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player2"))
        {
            // Show the letter when player 2 touches the heart
            if (letter != null)
                letter.SetActive(true);
        }
    }

    void Update()
    {
        // Press Space to hide the letter again
        if (letter != null && letter.activeSelf && Input.GetKeyDown(KeyCode.Space))
        {
            letter.SetActive(false);
        }
    }
}
