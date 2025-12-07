using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;
    public string horizontalInput = "Horizontal";
    public string jumpInput = "Jump";
    public float jumpForce = 5f;
    public float shortJumpMultiplier = 0.5f;
    public float fallMultiplier = 2f;

    [Header("Ground Check")]
    public Transform groundCheck;       // place this under the feet
    public float groundCheckRadius = 0.12f;
    public LayerMask groundLayer;       // Ground layer

    [Header("Key")]
    public Transform keyHoldPoint;      // small empty child above head (assign in Inspector)
    [HideInInspector] public bool hasKey = false;
    [HideInInspector] public string heldKeyID = null;
    private KeyItem heldKey = null;

    private Rigidbody2D rb;
    private bool isGrounded = false;
    private Vector2 platformVelocity = Vector2.zero;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // combine ground + player layers
        int combinedMask = groundLayer | LayerMask.GetMask("Player");

        // ground check (every frame)
        Collider2D hit = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, combinedMask);
        isGrounded = hit != null;

        // platform velocity (works if the object we stand on has a Rigidbody2D)
        if (isGrounded && hit.attachedRigidbody != null && hit.attachedRigidbody != rb)
            platformVelocity = hit.attachedRigidbody.linearVelocity;
        else
            platformVelocity = Vector2.zero;

        // Horizontal movement + platform
        float moveX = Input.GetAxis(horizontalInput);
        Vector2 targetVel = new Vector2(moveX * moveSpeed, rb.linearVelocity.y);
        rb.linearVelocity = new Vector2(targetVel.x + platformVelocity.x, targetVel.y);

        // Jump
        if (Input.GetButtonDown(jumpInput) && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            // detach any parenting or platform (not necessary here because we use velocity add)
        }

        // Short jump if release early
        if (Input.GetButtonUp(jumpInput) && rb.linearVelocity.y > 0)
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * shortJumpMultiplier);

        // faster falling
        if (rb.linearVelocity.y < 0)
            rb.linearVelocity += Vector2.up * Physics2D.gravity.y * (fallMultiplier - 1) * Time.deltaTime;
    }

    // Called from KeyItem when touched
    public void PickupKey(KeyItem key)
    {
        if (key == null) return;
        heldKey = key;
        hasKey = true;
        heldKeyID = key.keyID;

        // visually attach
        if (keyHoldPoint != null)
        {
            key.AttachTo(keyHoldPoint, Vector3.zero);
        }
        else
        {
            // fallback: parent to the player transform and place slightly above
            key.AttachTo(transform, new Vector3(0, 0.6f, 0));
        }

        // optionally do sound/effect here
    }

    // If you ever need to drop the key (not required)
    public void DropKey()
    {
        if (!hasKey || heldKey == null) return;
        heldKey.DetachFromPlayer();
        hasKey = false;
        heldKeyID = null;
        heldKey = null;
    }

    // debug visualization
    void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
    }
}
