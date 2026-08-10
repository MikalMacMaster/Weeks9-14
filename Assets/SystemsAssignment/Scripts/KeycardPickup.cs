using UnityEngine;
using UnityEngine.Events;

public class KeycardPickup : MonoBehaviour
{
    // this fires whenever the pickup gets collected - what it actually does
    // is set per-object in the Inspector, so the same script works for
    // the keycard and the speed boost with totally different results
    public UnityEvent onCollected;

    public void Collect()
    {
        onCollected.Invoke();

        // just hide it, it's been picked up
        gameObject.SetActive(false);
    }
}