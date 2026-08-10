using UnityEngine;
using System.Collections;

public class SlidingDoor : MonoBehaviour
{
    public Transform leftPanel;
    public Transform rightPanel;

    public float moveDistance = 1f;
    public float moveSpeed = 3f;

    private Vector3 leftClosedPos;
    private Vector3 rightClosedPos;
    private Vector3 leftOpenPos;
    private Vector3 rightOpenPos;

    private Coroutine moveCoroutine;

    private void Start()
    {
        // remember where the panels started so we know where "closed" is
        leftClosedPos = leftPanel.position;
        rightClosedPos = rightPanel.position;

        // open positions are just closed positions pushed outward
        leftOpenPos = leftClosedPos + Vector3.left * moveDistance;
        rightOpenPos = rightClosedPos + Vector3.right * moveDistance;
    }

    public void Open()
    {
        // if the door's already mid-move, cancel that and start fresh
        // so spamming the terminal doesn't stack coroutines
        if (moveCoroutine != null)
        {
            StopCoroutine(moveCoroutine);
        }

        moveCoroutine = StartCoroutine(MovePanels(leftOpenPos, rightOpenPos));
    }

    public void Close()
    {
        if (moveCoroutine != null)
        {
            StopCoroutine(moveCoroutine);
        }

        moveCoroutine = StartCoroutine(MovePanels(leftClosedPos, rightClosedPos));
    }

    // slides both panels toward whatever target positions get passed in
    private IEnumerator MovePanels(Vector3 leftTarget, Vector3 rightTarget)
    {
        while (Vector3.Distance(leftPanel.position, leftTarget) > 0.01f)
        {
            leftPanel.position = Vector3.MoveTowards(leftPanel.position, leftTarget, moveSpeed * Time.deltaTime);
            rightPanel.position = Vector3.MoveTowards(rightPanel.position, rightTarget, moveSpeed * Time.deltaTime);

            yield return null;
        }

        moveCoroutine = null;
    }
}