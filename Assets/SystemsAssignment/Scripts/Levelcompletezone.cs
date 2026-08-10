using UnityEngine;
using UnityEngine.InputSystem;

public class LevelCompleteZone : MonoBehaviour
{
    public Transform player;
    public float triggerDistance = 1f;

    public GameObject levelCompletePanel;

    // needs all these to manually put the level back to its starting state on restart
    public PlayerController playerController;
    public PlayerInventory playerInventory;
    public PlayerInteraction playerInteraction;
    public SlidingDoor door;
    public DoorLightController doorLight;

    private bool triggered = false;

    // stays locked out until the door's actually been opened, otherwise the
    // player could trigger this through the wall before even unlocking anything
    private bool unlocked = false;

    private Vector3 playerStartPosition;

    private void Start()
    {
        levelCompletePanel.SetActive(false);
        playerStartPosition = player.position;
    }

    // called from DoorTerminal's onAccessGranted event
    public void SetUnlocked()
    {
        unlocked = true;
    }

    private void Update()
    {
        if (triggered || !unlocked)
            return;

        if (Vector2.Distance(transform.position, player.position) <= triggerDistance)
        {
            triggered = true;

            levelCompletePanel.SetActive(true);
            playerController.SetCanMove(false);
        }
    }

    // wired to a Restart action on the PlayerInput component, press R to reset everything
    public void OnRestart(InputAction.CallbackContext context)
    {
        if (!context.performed)
            return;

        if (!triggered)
            return;

        triggered = false;
        unlocked = false;

        levelCompletePanel.SetActive(false);

        // put the player back where they started and let them move again
        player.position = playerStartPosition;
        playerController.SetCanMove(true);
        playerController.ResetSpeed();

        // undo everything the player picked up/unlocked
        playerInventory.ResetInventory();
        playerInteraction.ResetPickups();

        door.Close();
        doorLight.SetLocked();
    }
}