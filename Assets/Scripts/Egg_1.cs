

// // // // // using UnityEngine;

// // // // // public class Egg : MonoBehaviour
// // // // // {
// // // // //     public int points = 2;                  // 🟢 This egg gives +2 points
// // // // //     public GameObject popupPrefab;          // 🟢 Drag your ScorePopup prefab here in Inspector

// // // // //     void OnCollisionEnter2D(Collision2D collision)
// // // // //     {
// // // // //         // 🧺 If the egg touches the basket (Player)
// // // // //         if (collision.collider.CompareTag("Player"))
// // // // //         {
// // // // //             Debug.Log("Egg caught! +" + points + " points");

// // // // //             // Stop all physics
// // // // //             Rigidbody2D rb = GetComponent<Rigidbody2D>();
// // // // //             rb.linearVelocity = Vector2.zero;
// // // // //             rb.gravityScale = 0;
// // // // //             rb.simulated = false;

// // // // //             // Stick the egg inside the basket so it moves with it
// // // // //             transform.SetParent(collision.collider.transform);

// // // // //             // Adjust position so it looks inside the basket
// // // // //             Vector3 pos = transform.localPosition;
// // // // //             pos.y = -0.2f;
// // // // //             transform.localPosition = pos;

// // // // //             // 🟢 Add score to the total
// // // // //             if (ScoreManager.Instance != null)
// // // // //                 ScoreManager.Instance.AddScore(points);
// // // // //             else
// // // // //                 Debug.LogWarning("ScoreManager not found!");

// // // // //             // 🟢 Show floating +score popup that moves with the basket
// // // // //             if (popupPrefab != null)
// // // // //             {
// // // // //                 // Create popup slightly above basket
// // // // //                 GameObject popup = Instantiate(popupPrefab, transform.position + Vector3.up * 0.5f, Quaternion.identity);

// // // // //                 // Attach popup to basket so it follows its movement
// // // // //                 popup.transform.SetParent(collision.collider.transform, worldPositionStays: true);

// // // // //                 // Set popup text
// // // // //                 popup.GetComponent<ScorePopup>().SetText("+" + points);
// // // // //             }
// // // // //         }

// // // // //         // 💥 If the egg touches the ground
// // // // //         else if (collision.collider.CompareTag("Ground"))
// // // // //         {
// // // // //             Debug.Log("Egg hit the ground — destroyed!");
// // // // //             Destroy(gameObject);
// // // // //         }
// // // // //     }
// // // // // }

// // // // using UnityEngine;

// // // // public class Egg : MonoBehaviour
// // // // {
// // // //     public int points = 2;                  
// // // //     public GameObject popupPrefab;          

// // // //     void OnCollisionEnter2D(Collision2D collision)
// // // //     {
// // // //         if (collision.collider.CompareTag("Player"))
// // // //         {
// // // //             Debug.Log("Egg caught! +" + points + " points");

// // // //             Rigidbody2D rb = GetComponent<Rigidbody2D>();
// // // //             rb.linearVelocity = Vector2.zero;
// // // //             rb.gravityScale = 0;
// // // //             rb.simulated = false;

// // // //             transform.SetParent(collision.collider.transform);
// // // //             Vector3 pos = transform.localPosition;
// // // //             pos.y = -0.2f;
// // // //             transform.localPosition = pos;

// // // //             if (ScoreManager.Instance != null)
// // // //                 ScoreManager.Instance.AddScore(points);

// // // //             // 🟢 SHOW POPUP THAT FOLLOWS BASKET
// // // //             if (popupPrefab != null)
// // // //             {
// // // //                 GameObject popup = Instantiate(
// // // //                     popupPrefab,
// // // //                     transform.position + Vector3.up * 0.8f,
// // // //                     Quaternion.identity
// // // //                 );

// // // //                 // attach popup to basket so it moves along
// // // //                 popup.transform.SetParent(collision.collider.transform, worldPositionStays: true);

// // // //                 // set text to +2
// // // //                 popup.GetComponent<ScorePopup>().SetText("+" + points);
// // // //             }
// // // //         }
// // // //         else if (collision.collider.CompareTag("Ground"))
// // // //         {
// // // //             Debug.Log("Egg hit the ground — destroyed!");
// // // //             Destroy(gameObject);
// // // //         }
// // // //     }
// // // // }

// // // using UnityEngine;

// // // public class Egg : MonoBehaviour
// // // {
// // //     public int points = 2;                  
// // //     public GameObject popupPrefab;          

// // //     void OnCollisionEnter2D(Collision2D collision)
// // //     {
// // //         if (collision.collider.CompareTag("Player"))
// // //         {
// // //             Debug.Log("Egg caught! +" + points + " points");

// // //             Rigidbody2D rb = GetComponent<Rigidbody2D>();
// // //             rb.linearVelocity = Vector2.zero;
// // //             rb.gravityScale = 0;
// // //             rb.simulated = false;

// // //             transform.SetParent(collision.collider.transform);
// // //             Vector3 pos = transform.localPosition;
// // //             pos.y = -0.2f;
// // //             transform.localPosition = pos;

// // //             if (ScoreManager.Instance != null)
// // //                 ScoreManager.Instance.AddScore(points);

// // //             // 🟢 SHOW POPUP THAT FOLLOWS THE BASKET
// // //             if (popupPrefab != null)
// // //             {
// // //                 GameObject popup = Instantiate(
// // //                     popupPrefab,
// // //                     transform.position + Vector3.up * 0.8f,
// // //                     Quaternion.identity
// // //                 );

// // //                 // make popup follow basket
// // //                 popup.transform.SetParent(collision.collider.transform, worldPositionStays: true);

// // //                 // popup.GetComponent<ScorePopup>().SetText("+" + points);
// // //             }
// // //         }
// // //         else if (collision.collider.CompareTag("Ground"))
// // //         {
// // //             Debug.Log("Egg hit the ground — destroyed!");
// // //             Destroy(gameObject);
// // //         }
// // //     }
// // // }

// // using UnityEngine;

// // public class Egg : MonoBehaviour
// // {
// //     public int points = 2;                      // 🟢 +2 points for this egg
// //     public GameObject popupPrefab;              // 🟢 Drag ScorePopup prefab here

// //     void OnCollisionEnter2D(Collision2D collision)
// //     {
// //         if (collision.collider.CompareTag("Player"))
// //         {
// //             // Stop movement
// //             Rigidbody2D rb = GetComponent<Rigidbody2D>();
// //             rb.linearVelocity = Vector2.zero;
// //             rb.gravityScale = 0;
// //             rb.simulated = false;

// //             // Attach to basket
// //             transform.SetParent(collision.collider.transform);
// //             Vector3 pos = transform.localPosition;
// //             pos.y = -0.2f;
// //             transform.localPosition = pos;

// //             // Add score
// //             if (ScoreManager.Instance != null)
// //                 ScoreManager.Instance.AddScore(points);

// //             // Show popup text
// //             if (popupPrefab != null)
// //             {
// //                 GameObject popup = Instantiate(popupPrefab, collision.transform.position + Vector3.up * 1f, Quaternion.identity);
// //                 popup.GetComponent<ScorePopup>().SetText("+" + points);
// //                 popup.transform.SetParent(collision.transform); // move with basket
// //             }

// //             Debug.Log("Egg caught! +" + points + " points");
// //         }
// //         else if (collision.collider.CompareTag("Ground"))
// //         {
// //             Destroy(gameObject);
// //         }
// //     }
// // }

// using UnityEngine;

// public class Egg : MonoBehaviour
// {
//     public int points = 2;                      // 🟢 +2 points
//     public GameObject popupPrefab;              // 🟢 Drag ScorePopup prefab here

//     void OnCollisionEnter2D(Collision2D collision)
//     {
//         // 🧺 If egg touches the basket
//         if (collision.collider.CompareTag("Player"))
//         {
//             // Stop movement
//             Rigidbody2D rb = GetComponent<Rigidbody2D>();
//             rb.linearVelocity = Vector2.zero;
//             rb.gravityScale = 0;
//             rb.simulated = false;

//             // Stick inside basket
//             transform.SetParent(collision.collider.transform);
//             Vector3 pos = transform.localPosition;
//             pos.y = -0.2f;
//             transform.localPosition = pos;

//             // 🟢 Add score
//             if (ScoreManager.Instance != null)
//                 ScoreManager.Instance.AddScore(points);

//             // 🟢 Show popup text
//             if (popupPrefab != null)
//             {
//                 Canvas scoreCanvas = FindObjectOfType<Canvas>(); // find your ScoreCanvas
//                 GameObject popup = Instantiate(popupPrefab, scoreCanvas.transform);
//                 popup.transform.position = Camera.main.WorldToScreenPoint(
//                     collision.transform.position + Vector3.up * 1f
//                 );
//                 popup.GetComponent<ScorePopup>().SetText("+" + points);
//             }

//             Debug.Log("Egg caught! +" + points + " points");
//         }

//         // 💥 If egg hits the ground
//         else if (collision.collider.CompareTag("Ground"))
//         {
//             Destroy(gameObject);
//         }
//     }
// }


using UnityEngine;

public class Egg : MonoBehaviour
{
    public int points = 2;                      // 🟢 +2 points
    public GameObject popupPrefab;              // 🟢 Drag ScorePopup prefab here

    void OnCollisionEnter2D(Collision2D collision)
    {
        // 🧺 If egg touches the basket
        if (collision.collider.CompareTag("Player"))
        {
            // Stop movement
            Rigidbody2D rb = GetComponent<Rigidbody2D>();
            rb.linearVelocity = Vector2.zero;
            rb.gravityScale = 0;
            rb.simulated = false;

            // Stick inside basket
            transform.SetParent(collision.collider.transform);
            Vector3 pos = transform.localPosition;
            pos.y = -0.2f;
            transform.localPosition = pos;

            // 🟢 Add score
            if (ScoreManager.Instance != null)
                ScoreManager.Instance.AddScore(points);

            // 🟢 Show popup text
            if (popupPrefab != null)
            {
                Canvas scoreCanvas = FindObjectOfType<Canvas>(); // find your ScoreCanvas
                GameObject popup = Instantiate(popupPrefab, scoreCanvas.transform);
                popup.transform.position = Camera.main.WorldToScreenPoint(
                    collision.transform.position + Vector3.up * 1f
                );
                popup.GetComponent<ScorePopup>().SetText("+" + points);
            }

            Debug.Log("Egg caught! +" + points + " points");
        }

        // 💥 If egg hits the ground
        else if (collision.collider.CompareTag("Ground"))
        {
            // 🟥 Subtract 1 point for missing the egg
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

            Debug.Log("Egg missed! -1 point");
            Destroy(gameObject);
        }
    }
}
