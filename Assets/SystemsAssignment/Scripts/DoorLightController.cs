using UnityEngine;

public class DoorLightController : MonoBehaviour
{
    public Color lockedColor = Color.red;
    public Color unlockedColor = Color.green;

    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        // start red, door's locked until proven otherwise
        if (spriteRenderer != null)
        {
            spriteRenderer.color = lockedColor;
        }
    }

    public void SetUnlocked()
    {
        if (spriteRenderer != null)
        {
            spriteRenderer.color = unlockedColor;
        }
    }

    // used when resetting the level back to its starting state
    public void SetLocked()
    {
        if (spriteRenderer != null)
        {
            spriteRenderer.color = lockedColor;
        }
    }
}