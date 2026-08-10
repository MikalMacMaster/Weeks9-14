using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    // just tracks whether the player has the keycard - the terminal checks this
    public bool hasKeycard = false;

    public void GiveKeycard()
    {
        hasKeycard = true;

        Debug.Log("Keycard collected!");
    }

    // used when the level resets
    public void ResetInventory()
    {
        hasKeycard = false;
    }
}