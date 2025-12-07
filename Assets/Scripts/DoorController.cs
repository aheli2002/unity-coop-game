using UnityEngine;

public class DoorController : MonoBehaviour
{
    public ButtonController[] requiredButtons; // drag both buttons in Inspector
    public Animator animator;                  // door animator
    public Collider2D doorCollider;            // the blocking collider on the door

    private bool isOpen = false;

    void Reset()
    {
        doorCollider = GetComponent<Collider2D>();
        animator = GetComponent<Animator>();
    }

    void Start()
    {
        if (animator == null) animator = GetComponent<Animator>();
        if (doorCollider == null) doorCollider = GetComponent<Collider2D>();
        UpdateDoorState();
    }

    void Update()
    {
        // Poll the buttons each frame
        bool allPressed = true;
        foreach (var b in requiredButtons)
        {
            if (b == null || !b.IsPressed) { allPressed = false; break; }
        }

        if (allPressed != isOpen)
        {
            isOpen = allPressed;
            UpdateDoorState();
        }
    }

    void UpdateDoorState()
    {
        // Just play the animation, don't touch the collider
        animator.SetBool("Open", isOpen);
    }
}
