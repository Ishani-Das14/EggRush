// using UnityEngine;

// public class RopeMovement : MonoBehaviour
// {
//     // Start is called once before the first execution of Update after the MonoBehaviour is created
//     void Start()
//     {
        
//     }

//     // Update is called once per frame
//     void Update()
//     {
        
//     }
// }

using UnityEngine;

public class RopeMovement : MonoBehaviour
{
    [Header("Rope Motion Settings")]
    public float amplitude = 3f;  // increased vertical movement (was 0.5f)
    public float frequency = 3.5f;  // slower, smoother wave (was 5f)
    public bool swaySideToSide = true; // enable side swing motion

    private Vector3 startPos;

    void Start()
    {
        // Save the original position of the rope
        startPos = transform.position;
    }

    void Update()
    {
        // More visible up-down motion
        float offsetY = Mathf.Sin(Time.time * frequency) * amplitude;

        // Wider side-to-side motion
        float offsetX = 0;
        if (swaySideToSide)
        {
            offsetX = Mathf.Cos(Time.time * frequency * 0.8f) * amplitude * 0.8f;
        }

        // Apply stronger movement
        transform.position = startPos + new Vector3(offsetX, offsetY, 0);
    }
}



