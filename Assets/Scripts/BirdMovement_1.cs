using UnityEngine;

public class BirdMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 2f;      // how fast the bird moves
    public float moveRange = 3f;      // how far it moves left/right from its start
    private Vector3 startPosition;
    private int direction = 1;        // 1 = right, -1 = left

    void Start()
    {
        // store starting position
        startPosition = transform.position;
    }

    void Update()
    {
        // move the bird left and right
        transform.Translate(Vector3.right * direction * moveSpeed * Time.deltaTime);

        // check if the bird reached its limits
        if (Mathf.Abs(transform.position.x - startPosition.x) >= moveRange)
        {
            // flip direction
            direction *= -1;

            // flip sprite visually (optional)
            Vector3 scale = transform.localScale;
            scale.x *= -1;
            transform.localScale = scale;
        }
    }
}
