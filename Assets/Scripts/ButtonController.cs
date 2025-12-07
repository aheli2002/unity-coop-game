using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class ButtonController : MonoBehaviour
{
    public Animator animator;          // assign in inspector (Button's Animator)
    [Tooltip("Any Rigidbody2D or Collider2D entering will count (players, boxes).")]
    public int objectsOnButton = 0;    // inspector view for debugging (auto-updated)

    // Exposed property for Door to query
    public bool IsPressed => objectsOnButton > 0;

    void Reset()
    {
        // ensure the collider is a trigger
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
        // Optional: ignore certain layers if you want
        objectsOnButton++;
        UpdateAnimation();
    }

    private void OnTriggerExit22D(Collider2D other) // oops: keep method as OnTriggerExit2D
    {
        objectsOnButton = Mathf.Max(0, objectsOnButton - 1);
        UpdateAnimation();
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        objectsOnButton = Mathf.Max(0, objectsOnButton - 1);
        UpdateAnimation();
    }

    void UpdateAnimation()
    {
        if (animator != null)
            animator.SetBool("Pressed", IsPressed);
    }
}
