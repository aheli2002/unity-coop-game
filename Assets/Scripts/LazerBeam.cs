using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(BoxCollider2D))]
public class LaserBeam : MonoBehaviour
{
    [Header("Beam Logic")]
    public Vector2 beamDirection = Vector2.down;
    [Range(0.0f, 1.0f)]
    public float directionTolerance = 0.6f;
    public bool destroyBoxOnHit = false;
    public int maxHitsOnBox = 1;

    private Dictionary<PizzaBoxPickup, int> hits = new Dictionary<PizzaBoxPickup, int>();

    [Header("Beam Visuals")]
    public Transform laserSprite;
    public float maxBeamLength = 10f;
    public LayerMask beamBlockMask;

    // Internal
    private BoxCollider2D beamCollider;

    private void Awake()
    {
        beamCollider = GetComponent<BoxCollider2D>();
        beamCollider.isTrigger = true; // Ensure trigger
    }

    private void Reset()
    {
        beamDirection = Vector2.down;
    }

    private void Update()
    {
        UpdateLaserVisualAndCollider();
    }

    /// <summary>
    /// Updates both the visible beam length and the collider length.
    /// </summary>
    private void UpdateLaserVisualAndCollider()
    {
        float length = maxBeamLength;

        // Raycast to detect pizza box or blocker
        RaycastHit2D hit = Physics2D.Raycast(transform.position, beamDirection.normalized, maxBeamLength, beamBlockMask);
        if (hit.collider != null)
        {
            length = Vector2.Distance(transform.position, hit.point);
        }

        // 1. Adjust beam sprite
        if (laserSprite != null)
        {
            // Get the SpriteRenderer to know the original size
            SpriteRenderer sr = laserSprite.GetComponent<SpriteRenderer>();
            if (sr != null && sr.sprite != null)
            {
                float spriteWidth = sr.sprite.bounds.size.x; // world units
                laserSprite.localScale = new Vector3(length / spriteWidth, laserSprite.localScale.y, laserSprite.localScale.z);
            }
            else
            {
                // fallback if no SpriteRenderer
                laserSprite.localScale = new Vector3(length, laserSprite.localScale.y, laserSprite.localScale.z);
            }
        }

        // 2. Adjust collider to same length
        beamCollider.size = new Vector2(
            Mathf.Abs(beamDirection.x) > Mathf.Abs(beamDirection.y) ? length : beamCollider.size.x,
            Mathf.Abs(beamDirection.y) >= Mathf.Abs(beamDirection.x) ? length : beamCollider.size.y
        );

        // Offset collider so it starts at the laser origin
        beamCollider.offset = beamDirection.normalized * (length / 2f);
    }


    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerBoxes pBoxes = other.GetComponent<PlayerBoxes>();
        if (pBoxes == null) return;

        Vector2 laserPos = transform.position;
        Vector2 playerPos = pBoxes.transform.position;
        Vector2 toPlayer = playerPos - laserPos;

        if (toPlayer.sqrMagnitude < 0.0001f)
        {
            KillPlayer(pBoxes);
            return;
        }

        float dot = Vector2.Dot(toPlayer.normalized, beamDirection.normalized);
        if (dot < directionTolerance) return;

        PizzaBoxPickup.SlotType requiredSlot = (Mathf.Abs(beamDirection.y) >= Mathf.Abs(beamDirection.x))
            ? PizzaBoxPickup.SlotType.Top
            : PizzaBoxPickup.SlotType.Front;

        if (pBoxes.HasBoxInSlot(requiredSlot))
        {
            var boxPosOpt = pBoxes.GetBoxWorldPosition(requiredSlot);
            if (boxPosOpt.HasValue)
            {
                Vector2 boxPos = boxPosOpt.Value;
                float distBox = Vector2.Distance(laserPos, boxPos);
                float distPlayer = Vector2.Distance(laserPos, playerPos);

                if (distBox < distPlayer - 0.01f)
                {
                    if (destroyBoxOnHit)
                    {
                        Collider2D[] hitsColl = Physics2D.OverlapPointAll(boxPos);
                        foreach (var c in hitsColl)
                        {
                            var pb = c.GetComponent<PizzaBoxPickup>();
                            if (pb != null)
                            {
                                if (!hits.ContainsKey(pb)) hits[pb] = 0;
                                hits[pb]++;
                                if (hits[pb] >= Mathf.Max(1, maxHitsOnBox))
                                {
                                    pBoxes.DestroyBoxInSlot(requiredSlot);
                                    hits.Remove(pb);
                                }
                                break;
                            }
                        }
                    }
                    return; // blocked
                }
            }
        }

        KillPlayer(pBoxes);
    }

    private void KillPlayer(PlayerBoxes pBoxes)
    {
        LevelManager.Instance?.RestartLevel();
    }
}
