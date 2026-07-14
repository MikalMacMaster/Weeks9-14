using UnityEngine;

public class GrowTree : MonoBehaviour
{
    public float treeGrowDuration;

    public float appleGrowDuration;

    public Transform appleTransform;

    private float appleGrowProgress = 0f;
    private float treeGrowProgress = 0f;
    private bool OnGrowPressed = false;
    private bool OnTreeGrowDone = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (OnGrowPressed)
        {
            treeGrowProgress += Time.deltaTime;
            transform.localScale = Vector3.Lerp(Vector3.zero, Vector3.one, treeGrowProgress / treeGrowDuration);
        }

        if (OnTreeGrowDone)
        {
            appleGrowProgress += Time.deltaTime;
            appleTransform.localScale = Vector3.Lerp(Vector3.zero, Vector3.one, appleGrowProgress / appleGrowDuration);
        }
    }

    public void OnGrow()
    {
        OnGrowPressed = true;
    }

}
