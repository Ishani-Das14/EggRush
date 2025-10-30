

// using UnityEngine;

// public class Egg_spoiled : MonoBehaviour
// {
//     private bool isCaught = false;
//     private Rigidbody2D rb;
//     public int penaltyPoints = -5;      // negative points
//     public float fallSpeed = 2.0f;      // fall speed
//     private float groundY = -4.1f;      // adjust to match your ground level

//     void Start()
//     {
//         rb = GetComponent<Rigidbody2D>();
//         if (rb != null)
//         {
//             rb.gravityScale = fallSpeed;
//         }
//     }

//     void Update()
//     {
//         // 🔥 Safety check — destroy if it goes below ground level
//         if (!isCaught && transform.position.y <= groundY)
//         {
//             Debug.Log("Bomb Egg fell past ground — destroyed!");
//             Destroy(gameObject);
//         }
//     }

//     void OnCollisionEnter2D(Collision2D collision)
//     {
//         if (!isCaught && collision.collider.CompareTag("Player"))
//         {
//             isCaught = true;
//             Debug.Log("💣 Bomb Egg caught! " + penaltyPoints + " points");

//             if (rb != null)
//             {
//                 rb.linearVelocity = Vector2.zero;
//                 rb.gravityScale = 0;
//                 rb.simulated = false;
//             }

//             transform.SetParent(collision.collider.transform);
//             Vector3 pos = transform.localPosition;
//             pos.y = -0.15f;
//             transform.localPosition = pos;
//         }
//         else if (!isCaught && collision.collider.CompareTag("Ground"))
//         {
//             Debug.Log("Bomb Egg hit the ground — destroyed!");
//             Destroy(gameObject);
//         }
//     }
// }


using UnityEngine;

public class Egg_spoiled : MonoBehaviour
{
    private bool isCaught = false;
    private Rigidbody2D rb;
    public int penaltyPoints = -5;      // negative points
    public float fallSpeed = 2.0f;      // fall speed
    private float groundY = -4.1f;      // adjust to match your ground level

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.gravityScale = fallSpeed;
        }
    }

    void Update()
    {
        // 🔥 Safety check — destroy if it goes below ground level
        if (!isCaught && transform.position.y <= groundY)
        {
            Debug.Log("Bomb Egg fell past ground — destroyed!");
            Destroy(gameObject);
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (!isCaught && collision.collider.CompareTag("Player"))
        {
            isCaught = true;
            Debug.Log("💣 Bomb Egg caught! " + penaltyPoints + " points");

            if (rb != null)
            {
                rb.linearVelocity = Vector2.zero;
                rb.gravityScale = 0;
                rb.simulated = false;
            }

            transform.SetParent(collision.collider.transform);
            Vector3 pos = transform.localPosition;
            pos.y = -0.15f;
            transform.localPosition = pos;

            // 🟥 Trigger Game Over when the spoiled egg is caught
            if (GameOverManager.Instance != null)
            {
                GameOverManager.Instance.GameOver();
            }
            else
            {
                Debug.LogWarning("GameOverManager instance not found!");
            }
        }
        else if (!isCaught && collision.collider.CompareTag("Ground"))
        {
            Debug.Log("Bomb Egg hit the ground — destroyed!");
            Destroy(gameObject);
        }
    }
}
