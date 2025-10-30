


// // // // // using UnityEngine;

// // // // // public class GoldenEgg : MonoBehaviour
// // // // // {
// // // // //     private bool isCaught = false;
// // // // //     private Rigidbody2D rb;
// // // // //     public int bonusPoints = 5;      
// // // // //     public float fallSpeed = 3.0f;
// // // // //     public GameObject popupPrefab;   // 🟢 appears in Inspector

// // // // //     void Start()
// // // // //     {
// // // // //         rb = GetComponent<Rigidbody2D>();
// // // // //         if (rb != null)
// // // // //         {
// // // // //             rb.gravityScale = fallSpeed;
// // // // //         }
// // // // //     }

// // // // //     void OnCollisionEnter2D(Collision2D collision)
// // // // //     {
// // // // //         if (!isCaught && collision.collider.CompareTag("Player"))
// // // // //         {
// // // // //             isCaught = true;
// // // // //             Debug.Log("Golden Egg caught! +" + bonusPoints + " points");

// // // // //             if (rb != null)
// // // // //             {
// // // // //                 rb.linearVelocity = Vector2.zero;
// // // // //                 rb.gravityScale = 0;
// // // // //                 rb.simulated = false;
// // // // //             }

// // // // //             transform.SetParent(collision.collider.transform);
// // // // //             Vector3 pos = transform.localPosition;
// // // // //             pos.y = -0.15f;
// // // // //             transform.localPosition = pos;

// // // // //             // Add score
// // // // //             if (ScoreManager.Instance != null)
// // // // //                 ScoreManager.Instance.AddScore(bonusPoints);

// // // // //             // 🟡 Show popup
// // // // //             if (popupPrefab != null)
// // // // //             {
// // // // //                 GameObject popup = Instantiate(popupPrefab, transform.position + Vector3.up * 0.5f, Quaternion.identity);
// // // // //                 popup.GetComponent<ScorePopup>().SetText("+" + bonusPoints);
// // // // //             }
// // // // //             else
// // // // //             {
// // // // //                 Debug.LogWarning("⚠️ Popup prefab not assigned for GoldenEgg!");
// // // // //             }
// // // // //         }
// // // // //         else if (!isCaught && collision.collider.CompareTag("Ground"))
// // // // //         {
// // // // //             Debug.Log("Golden Egg missed — destroyed!");
// // // // //             Destroy(gameObject);
// // // // //         }
// // // // //     }
// // // // // }


// // // // using UnityEngine;

// // // // public class GoldenEgg : MonoBehaviour
// // // // {
// // // //     private bool isCaught = false;
// // // //     private Rigidbody2D rb;
// // // //     public int bonusPoints = 5;      
// // // //     public float fallSpeed = 3.0f;
// // // //     public GameObject popupPrefab;   

// // // //     void Start()
// // // //     {
// // // //         rb = GetComponent<Rigidbody2D>();
// // // //         if (rb != null)
// // // //         {
// // // //             rb.gravityScale = fallSpeed;
// // // //         }
// // // //     }

// // // //     void OnCollisionEnter2D(Collision2D collision)
// // // //     {
// // // //         if (!isCaught && collision.collider.CompareTag("Player"))
// // // //         {
// // // //             isCaught = true;
// // // //             Debug.Log("Golden Egg caught! +" + bonusPoints + " points");

// // // //             if (rb != null)
// // // //             {
// // // //                 rb.linearVelocity = Vector2.zero;
// // // //                 rb.gravityScale = 0;
// // // //                 rb.simulated = false;
// // // //             }

// // // //             transform.SetParent(collision.collider.transform);
// // // //             Vector3 pos = transform.localPosition;
// // // //             pos.y = -0.15f;
// // // //             transform.localPosition = pos;

// // // //             if (ScoreManager.Instance != null)
// // // //                 ScoreManager.Instance.AddScore(bonusPoints);

// // // //             // 🟡 SHOW POPUP THAT FOLLOWS BASKET
// // // //             if (popupPrefab != null)
// // // //             {
// // // //                 GameObject popup = Instantiate(
// // // //                     popupPrefab,
// // // //                     transform.position + Vector3.up * 0.8f,
// // // //                     Quaternion.identity
// // // //                 );

// // // //                 // attach popup to basket so it moves along
// // // //                 popup.transform.SetParent(collision.collider.transform, worldPositionStays: true);

// // // //                 // set text to +5
// // // //                 popup.GetComponent<ScorePopup>().SetText("+" + bonusPoints);
// // // //             }
// // // //         }
// // // //         else if (!isCaught && collision.collider.CompareTag("Ground"))
// // // //         {
// // // //             Debug.Log("Golden Egg missed — destroyed!");
// // // //             Destroy(gameObject);
// // // //         }
// // // //     }
// // // // }

// // // using UnityEngine;

// // // public class GoldenEgg : MonoBehaviour
// // // {
// // //     private bool isCaught = false;
// // //     private Rigidbody2D rb;
// // //     public int bonusPoints = 5;
// // //     public float fallSpeed = 3.0f;
// // //     public GameObject popupPrefab;

// // //     void Start()
// // //     {
// // //         rb = GetComponent<Rigidbody2D>();
// // //         if (rb != null)
// // //         {
// // //             rb.gravityScale = fallSpeed;
// // //         }
// // //     }

// // //     void OnCollisionEnter2D(Collision2D collision)
// // //     {
// // //         if (!isCaught && collision.collider.CompareTag("Player"))
// // //         {
// // //             isCaught = true;
// // //             Debug.Log("Golden Egg caught! +" + bonusPoints + " points");

// // //             if (rb != null)
// // //             {
// // //                 rb.linearVelocity = Vector2.zero;
// // //                 rb.gravityScale = 0;
// // //                 rb.simulated = false;
// // //             }

// // //             transform.SetParent(collision.collider.transform);
// // //             Vector3 pos = transform.localPosition;
// // //             pos.y = -0.15f;
// // //             transform.localPosition = pos;

// // //             if (ScoreManager.Instance != null)
// // //                 ScoreManager.Instance.AddScore(bonusPoints);

// // //             // 🟡 SHOW POPUP THAT FOLLOWS THE BASKET
// // //             if (popupPrefab != null)
// // //             {
// // //                 GameObject popup = Instantiate(
// // //                     popupPrefab,
// // //                     transform.position + Vector3.up * 0.8f,
// // //                     Quaternion.identity
// // //                 );

// // //                 popup.transform.SetParent(collision.collider.transform, worldPositionStays: true);

// // //                 // popup.GetComponent<ScorePopup>().SetText("+" + bonusPoints);
// // //             }
// // //         }
// // //         else if (!isCaught && collision.collider.CompareTag("Ground"))
// // //         {
// // //             Debug.Log("Golden Egg missed — destroyed!");
// // //             Destroy(gameObject);
// // //         }
// // //     }
// // // }



// // using UnityEngine;

// // public class GoldenEgg : MonoBehaviour
// // {
// //     public int bonusPoints = 5;                 // 🟡 +5 points
// //     public float fallSpeed = 3.0f;              // faster fall
// //     public GameObject popupPrefab;              // 🟡 Drag ScorePopup prefab here

// //     private bool isCaught = false;
// //     private Rigidbody2D rb;

// //     void Start()
// //     {
// //         rb = GetComponent<Rigidbody2D>();
// //         if (rb != null)
// //             rb.gravityScale = fallSpeed;
// //     }

// //     void OnCollisionEnter2D(Collision2D collision)
// //     {
// //         if (!isCaught && collision.collider.CompareTag("Player"))
// //         {
// //             isCaught = true;

// //             if (rb != null)
// //             {
// //                 rb.linearVelocity = Vector2.zero;
// //                 rb.gravityScale = 0;
// //                 rb.simulated = false;
// //             }

// //             transform.SetParent(collision.collider.transform);
// //             Vector3 pos = transform.localPosition;
// //             pos.y = -0.15f;
// //             transform.localPosition = pos;

// //             // Add score
// //             if (ScoreManager.Instance != null)
// //                 ScoreManager.Instance.AddScore(bonusPoints);

// //             // 🟡 Show popup text
// //             if (popupPrefab != null)
// //             {
// //                 GameObject popup = Instantiate(popupPrefab, collision.transform.position + Vector3.up * 1f, Quaternion.identity);
// //                 popup.GetComponent<ScorePopup>().SetText("+" + bonusPoints);
// //                 popup.transform.SetParent(collision.transform); // move with basket
// //             }

// //             Debug.Log("Golden Egg caught! +" + bonusPoints + " points");
// //         }
// //         else if (!isCaught && collision.collider.CompareTag("Ground"))
// //         {
// //             Destroy(gameObject);
// //         }
// //     }
// // }


// using UnityEngine;

// public class GoldenEgg : MonoBehaviour
// {
//     public int bonusPoints = 5;                 // 🟡 +5 points
//     public float fallSpeed = 3.0f;              // faster fall
//     public GameObject popupPrefab;              // 🟡 Drag ScorePopup_2 prefab here

//     private bool isCaught = false;
//     private Rigidbody2D rb;

//     void Start()
//     {
//         rb = GetComponent<Rigidbody2D>();
//         if (rb != null)
//             rb.gravityScale = fallSpeed;
//     }

//     void OnCollisionEnter2D(Collision2D collision)
//     {
//         // 🧺 When the egg touches the basket
//         if (!isCaught && collision.collider.CompareTag("Player"))
//         {
//             isCaught = true;

//             if (rb != null)
//             {
//                 rb.linearVelocity = Vector2.zero;
//                 rb.gravityScale = 0;
//                 rb.simulated = false;
//             }

//             // Stick the egg inside the basket
//             transform.SetParent(collision.collider.transform);
//             Vector3 pos = transform.localPosition;
//             pos.y = -0.15f;
//             transform.localPosition = pos;

//             // 🟡 Add score
//             if (ScoreManager.Instance != null)
//                 ScoreManager.Instance.AddScore(bonusPoints);

//             // 🟡 Show popup text INSIDE Canvas
//             if (popupPrefab != null)
//             {
//                 // find your main Canvas in the scene
//                 Canvas scoreCanvas = FindObjectOfType<Canvas>();
//                 if (scoreCanvas != null)
//                 {
//                     // create popup inside Canvas
//                     GameObject popup = Instantiate(popupPrefab, scoreCanvas.transform);

//                     // convert basket position (world) → screen space (UI)
//                     popup.transform.position = Camera.main.WorldToScreenPoint(
//                         collision.transform.position + Vector3.up * 1f
//                     );

//                     // set popup text
//                     popup.GetComponent<ScorePopup_2>().SetText("+" + bonusPoints);

//                     Debug.Log("🟡 Popup created inside Canvas!");
//                 }
//                 else
//                 {
//                     Debug.LogWarning("❌ No Canvas found for ScorePopup_2!");
//                 }
//             }

//             Debug.Log("Golden Egg caught! +" + bonusPoints + " points");
//         }

//         // 💥 When egg hits the ground
//         else if (!isCaught && collision.collider.CompareTag("Ground"))
//         {
//             Destroy(gameObject);
//         }
//     }
// }

using UnityEngine;

public class GoldenEgg : MonoBehaviour
{
    public int bonusPoints = 5;                // 🟡 +5 points when caught
    public GameObject popupPrefab;             // 🟡 Drag ScorePopup prefab here

    private bool isCaught = false;
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        // 🧺 If golden egg touches the basket
        if (!isCaught && collision.collider.CompareTag("Player"))
        {
            isCaught = true;

            // Stop falling
            rb.linearVelocity = Vector2.zero;
            rb.gravityScale = 0;
            rb.simulated = false;

            // Stick inside basket
            transform.SetParent(collision.collider.transform);
            Vector3 pos = transform.localPosition;
            pos.y = -0.15f;
            transform.localPosition = pos;

            // 🟢 Add +5 score
            if (ScoreManager.Instance != null)
                ScoreManager.Instance.AddScore(bonusPoints);

            // 🟢 Show +5 popup
            if (popupPrefab != null)
            {
                Canvas scoreCanvas = FindObjectOfType<Canvas>();
                GameObject popup = Instantiate(popupPrefab, scoreCanvas.transform);
                popup.transform.position = Camera.main.WorldToScreenPoint(
                    collision.transform.position + Vector3.up * 1f
                );
                popup.GetComponent<ScorePopup>().SetText("+" + bonusPoints);
            }

            Debug.Log("Golden Egg caught! +" + bonusPoints + " points");
        }

        // 💥 If golden egg hits the ground
        else if (!isCaught && collision.collider.CompareTag("Ground"))
        {
            // 🟥 Subtract 1 point for missing golden egg
            if (ScoreManager.Instance != null)
                ScoreManager.Instance.AddScore(-1);

            // 🟥 Show -1 popup
            if (popupPrefab != null)
            {
                Canvas scoreCanvas = FindObjectOfType<Canvas>();
                GameObject popup = Instantiate(popupPrefab, scoreCanvas.transform);
                popup.transform.position = Camera.main.WorldToScreenPoint(
                    transform.position + Vector3.up * 0.5f
                );
                popup.GetComponent<ScorePopup>().SetText("-1");
            }

            Debug.Log("Golden Egg missed! -1 point");
            Destroy(gameObject);
        }
    }
}

