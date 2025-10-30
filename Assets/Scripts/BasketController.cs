// using UnityEngine;

// public class BasketController : MonoBehaviour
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

public class BasketController : MonoBehaviour
{
    public float moveSpeed = 10f; // speed of left-right movement
    private float screenLimit = 8f; // limit movement to screen edges

    void Update()
    {
        // Get horizontal input (A/D or Left/Right arrow keys)
        float moveInput = Input.GetAxis("Horizontal");

        // Move basket along X-axis
        transform.Translate(Vector2.right * moveInput * moveSpeed * Time.deltaTime);

        // Clamp basket position so it doesn’t go off-screen
        float clampedX = Mathf.Clamp(transform.position.x, -screenLimit, screenLimit);
        transform.position = new Vector3(clampedX, transform.position.y, transform.position.z);
    }
}

