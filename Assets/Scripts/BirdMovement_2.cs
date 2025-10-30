// 

using UnityEngine;

public class BirdMovement2 : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 2.5f;
    public float moveRange = 2f;
    public float bobHeight = 0.2f;
    public float bobSpeed = 2f;

    private Vector3 startPosition;
    private int direction = 1;
    private float bobTimer = 0f;
    private SpriteRenderer spriteRenderer;

    void Start()
    {
        startPosition = transform.position;
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        // Move left and right
        transform.Translate(Vector3.right * direction * moveSpeed * Time.deltaTime);

        // Smooth up-down motion
        bobTimer += Time.deltaTime * bobSpeed;
        float newY = startPosition.y + Mathf.Sin(bobTimer) * bobHeight;
        transform.position = new Vector3(transform.position.x, newY, transform.position.z);

        // Flip when reaching movement limits
        if (Mathf.Abs(transform.position.x - startPosition.x) >= moveRange)
        {
            direction *= -1;

            // Flip sprite instead of scale (prevents rotation issues)
            if (spriteRenderer != null)
                spriteRenderer.flipX = !spriteRenderer.flipX;
        }

        // Ensure rotation stays fixed
        transform.rotation = Quaternion.identity;
    }
}

