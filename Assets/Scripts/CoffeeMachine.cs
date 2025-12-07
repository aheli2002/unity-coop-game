//using System.Diagnostics;
using UnityEngine;

public class CoffeeMachine : MonoBehaviour
{
    [Header("Required item IDs")]
    public string beansKeyID = "Beans";
    public string waterKeyID = "Water";

    [Header("Mug reference (assign in inspector)")]
    public Mug mugUnderMachine;

    private bool hasBeans = false;
    private bool hasWater = false;
    private bool processed = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player1") && !other.CompareTag("Player2"))
            return;

        PlayerController player = other.GetComponent<PlayerController>();
        if (player == null || !player.hasKey) return;

        // check if this player is holding one of the needed items
        if (!hasBeans && player.heldKeyID == beansKeyID)
        {
            hasBeans = true;
            Debug.Log("CoffeeMachine: Beans delivered!");
        }

        if (!hasWater && player.heldKeyID == waterKeyID)
        {
            hasWater = true;
            Debug.Log("CoffeeMachine: Water delivered!");
        }

        TryProcess();
    }

    private void TryProcess()
    {
        if (processed) return;
        if (mugUnderMachine == null) return;

        if (hasBeans && hasWater)
        {
            mugUnderMachine.Fill();
            processed = true;
            Debug.Log("CoffeeMachine: Mug filled!");
        }
    }
}
