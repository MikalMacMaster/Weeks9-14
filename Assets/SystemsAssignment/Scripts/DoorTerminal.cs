using UnityEngine;
using UnityEngine.Events;

public class DoorTerminal : MonoBehaviour
{
    // whatever's wired in here in the Inspector runs when access is granted -
    // right now that's opening the door, turning the light green, and unlocking the exit
    public UnityEvent onAccessGranted;

    public PlayerInventory playerInventory;

    public void TryOpenDoor()
    {
        if (playerInventory == null)
        {
            Debug.LogWarning("Player Inventory is not assigned!");
            return;
        }

        if (playerInventory.hasKeycard)
        {
            Debug.Log("Access Granted!");

            onAccessGranted.Invoke();
        }
        else
        {
            Debug.Log("Access Denied! You need a keycard.");
        }
    }
}