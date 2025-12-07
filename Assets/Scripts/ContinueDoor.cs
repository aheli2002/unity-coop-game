//using System.Diagnostics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ContinueDoor : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // Check if a level was saved
            if (PlayerPrefs.HasKey("LastLevel"))
            {
                string lastLevel = PlayerPrefs.GetString("LastLevel");
                SceneManager.LoadScene(lastLevel);
            }
            else
            {
                Debug.Log("No saved level found!");
                // Optional: Show a message to the player
            }
        }
    }
}
