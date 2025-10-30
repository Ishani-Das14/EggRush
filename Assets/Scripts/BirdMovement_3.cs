// using UnityEngine;

// public class BirdMovement3 : MonoBehaviour
// {
//     [Header("Movement Settings")]
//     public float moveSpeed = 3f;        // slightly faster
//     public float moveRange = 3f;        // wider movement range
//     public float bobHeight = 0.3f;      // higher bobbing
//     public float bobSpeed = 2.5f;       // a bit quicker up-down

//     private Vector3 startPosition;
//     private int direction = 1;
//     private float bobTimer = 0f;
//     private SpriteRenderer spriteRenderer;

//     void Start()
//     {
//         startPosition = transform.position;
//         spriteRenderer = GetComponent<SpriteRenderer>();
//     }

//     void Update()
//     {
//         // Move left and right
//         transform.Translate(Vector3.right * direction * moveSpeed * Time.deltaTime);

//         // Smooth up-down bobbing
//         bobTimer += Time.deltaTime * bobSpeed;
//         float newY = startPosition.y + Mathf.Sin(bobTimer) * bobHeight;
//         transform.position = new Vector3(transform.position.x, newY, transform.position.z);

//         // Flip when reaching movement limits
//         if (Mathf.Abs(transform.position.x - startPosition.x) >= moveRange)
//         {
//             direction *= -1;

//             // Flip sprite visually
//             if (spriteRenderer != null)
//                 spriteRenderer.flipX = !spriteRenderer.flipX;
//         }

//         // Keep rotation stable
//         transform.rotation = Quaternion.identity;
//     }
// }



using UnityEngine;

public class BirdMovement3 : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 2.5f;     // walking speed
    public float moveRange = 3f;       // how far left/right it walks
    private Vector3 startPosition;
    private int direction = 1;         // 1 = right, -1 = left
    private SpriteRenderer spriteRenderer;

    void Start()
    {
        startPosition = transform.position;
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        // Move only left and right along the rope
        transform.Translate(Vector3.right * direction * moveSpeed * Time.deltaTime);

        // Flip direction when reaching limits
        if (Mathf.Abs(transform.position.x - startPosition.x) >= moveRange)
        {
            direction *= -1; // turn around

            // Flip sprite so it faces walking direction
            if (spriteRenderer != null)
                spriteRenderer.flipX = !spriteRenderer.flipX;
        }

        // Keep perfectly horizontal (no rotation or flying)
        transform.rotation = Quaternion.identity;
        transform.position = new Vector3(transform.position.x, startPosition.y, transform.position.z);
    }
}

