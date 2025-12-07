using UnityEngine;
using UnityEngine.Rendering.Universal; // Needed for Light2D

[RequireComponent(typeof(Collider2D))]
public class LightSwitch : MonoBehaviour
{
    public Animator animator; // assign in inspector (Button's Animator)
    [Tooltip("Any Rigidbody2D or Collider2D entering will count (players, boxes).")]
    public int objectsOnButton = 0; // inspector view for debugging (auto-updated)

    // Light control
    public Light2D globalLight; // Assign your Global Light 2D here
    public float lightOnIntensity = 1f;

    private bool hasBeenPressed = false;

    // Exposed property for Door to query
    public bool IsPressed => hasBeenPressed;

    void Reset()
    {
        var c = GetComponent<Collider2D>();
        c.isTrigger = true;
    }

    private void Start()
    {
        if (animator == null) animator = GetComponent<Animator>();
        UpdateAnimation();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!hasBeenPressed)
        {
            objectsOnButton++;
            hasBeenPressed = true;
            UpdateAnimation();
        }
    }

    // No need for OnTriggerExit2D anymore for light control
    private void OnTriggerExit2D(Collider2D other)
    {
        objectsOnButton = Mathf.Max(0, objectsOnButton - 1);
    }

    void UpdateAnimation()
    {
        if (animator != null)
            animator.SetBool("Pressed", hasBeenPressed);

        if (hasBeenPressed && globalLight != null)
        {
            globalLight.intensity = lightOnIntensity;
        }
    }
}
