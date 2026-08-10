using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;

    private float startingSpeed;
    private Vector2 movement;

    // lets other scripts freeze the player without touching Time.timeScale,
    // e.g. when the level complete screen is up
    private bool canMove = true;

    private void Start()
    {
        // remember the base speed so a speed boost can be undone later
        startingSpeed = moveSpeed;
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        movement = context.ReadValue<Vector2>();
    }

    private void Update()
    {
        if (!canMove)
            return;

        transform.position += (Vector3)(movement * moveSpeed * Time.deltaTime);
    }

    public void SetCanMove(bool value)
    {
        canMove = value;
    }

    // second pickup response - wired to the speed boost pickup's onCollected event
    public void BoostSpeed(float amount)
    {
        moveSpeed += amount;
    }

    // used when the level resets
    public void ResetSpeed()
    {
        moveSpeed = startingSpeed;
    }
}