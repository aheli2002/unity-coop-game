using UnityEngine;

public class GameManager : MonoBehaviour
{
    void Start()
    {
        // Force the game to start at 1920x1080 fullscreen
        Screen.SetResolution(1920, 1080, true);

        // Lock the aspect ratio to 16:9 (will add letterboxing if needed)
        Camera.main.aspect = 16f / 9f;
    }
}
