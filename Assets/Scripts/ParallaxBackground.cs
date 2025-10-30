using UnityEngine;

public class ParallaxBackground : MonoBehaviour
{
    public float moveSpeed = 0.2f; // smaller = slower, for background layers
    private Vector3 startPos;

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        // Move slightly left & right over time (looping motion)
        float offset = Mathf.Sin(Time.time * moveSpeed) * 0.5f;
        transform.position = new Vector3(startPos.x + offset, startPos.y, startPos.z);
    }
}
