using UnityEngine;
using UnityEngine.SceneManagement; // Needed to change scenes

public class DoorScript : MonoBehaviour
{
    public string nextSceneName; // Set this in Inspector
    private bool player1AtDoor = false;
    private bool player2AtDoor = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player1"))
        {
            player1AtDoor = true;
        }
        else if (other.CompareTag("Player2"))
        {
            player2AtDoor = true;
        }

        CheckBothPlayers();
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player1"))
        {
            player1AtDoor = false;
        }
        else if (other.CompareTag("Player2"))
        {
            player2AtDoor = false;
        }
    }

    private void CheckBothPlayers()
    {
        if (player1AtDoor && player2AtDoor)
        {
            // Save progress before loading the next scene
            PlayerPrefs.SetString("LastLevel", nextSceneName);
            PlayerPrefs.Save();

            // Load the next scene
            SceneManager.LoadScene(nextSceneName);
        }
    }
}
