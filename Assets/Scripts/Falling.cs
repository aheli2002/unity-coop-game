using UnityEngine;

public class Falling : MonoBehaviour
{
    [Tooltip("How fast the object falls (units per second).")]
    public float fallSpeed = 2f; // editable in Inspector

    [Tooltip("Y position at which the object stops falling.")]
    public float stopY = -4f; // editable in Inspector

    void Update()
    {
        // If the object hasn't reached the stop position, move it down
        if (transform.position.y > stopY)
        {
            transform.Translate(Vector3.down * fallSpeed * Time.deltaTime);
        }
    }
}
