using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using System.Collections.Generic;

public class PlayerInteraction : MonoBehaviour
{
    public float interactionRange = 1.5f;

    // any pickup dropped in here gets checked automatically, no need to
    // add a new field every time i add a new pickup type
    public List<KeycardPickup> pickups;
    public DoorTerminal terminal;

    public TMP_Text promptText;

    // runs every frame so the prompt shows/hides as the player walks around
    private void Update()
    {
        KeycardPickup nearbyPickup = GetNearbyPickup();

        if (nearbyPickup != null)
        {
            SetPrompt("Press E to pick up");
            return;
        }

        if (terminal != null &&
            Vector2.Distance(transform.position, terminal.transform.position) <= interactionRange)
        {
            SetPrompt("Press E to use keycard");
            return;
        }

        // nothing nearby, clear the prompt
        SetPrompt("");
    }

    // finds the closest active pickup in range, or null if nothing's close enough
    private KeycardPickup GetNearbyPickup()
    {
        foreach (KeycardPickup pickup in pickups)
        {
            if (pickup == null || !pickup.gameObject.activeSelf)
                continue;

            if (Vector2.Distance(transform.position, pickup.transform.position) <= interactionRange)
            {
                return pickup;
            }
        }

        return null;
    }

    private void SetPrompt(string message)
    {
        if (promptText == null)
            return;

        promptText.text = message;
        promptText.gameObject.SetActive(!string.IsNullOrEmpty(message));
    }

    // re-enables every pickup, used when the level resets after finishing
    public void ResetPickups()
    {
        foreach (KeycardPickup pickup in pickups)
        {
            if (pickup != null)
            {
                pickup.gameObject.SetActive(true);
            }
        }
    }

    public void OnInteract(InputAction.CallbackContext context)
    {
        // only fire once per press, not on every phase change
        if (!context.performed)
            return;

        // check pickups first, terminal second - only one interaction per press
        KeycardPickup nearbyPickup = GetNearbyPickup();

        if (nearbyPickup != null)
        {
            nearbyPickup.Collect();
            return;
        }

        if (terminal != null)
        {
            float terminalDistance = Vector2.Distance(
                transform.position,
                terminal.transform.position
            );

            if (terminalDistance <= interactionRange)
            {
                terminal.TryOpenDoor();
                return;
            }
        }

        Debug.Log("Nothing in range.");
    }
}