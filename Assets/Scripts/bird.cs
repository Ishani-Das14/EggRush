// using System.Collections;
// using UnityEngine;

// public class SmartBirdSpawner : MonoBehaviour
// {
//     [Header("Egg Options")]
//     public GameObject[] eggPrefabs;      // all types of eggs (normal, golden, bomb)

//     [Header("Timing Settings")]
//     public float minDelay = 1.0f;        // shortest delay between drops
//     public float maxDelay = 3.5f;        // longest delay between drops

//     [Header("Drop Settings")]
//     public float dropOffsetY = 0.5f;     // how far below the bird eggs appear

//     private bool isSpawning = true;

//     void Start()
//     {
//         StartCoroutine(LayEggs());
//     }

//     IEnumerator LayEggs()
//     {
//         while (isSpawning)
//         {
//             // Wait a random amount of time before next drop
//             yield return new WaitForSeconds(Random.Range(minDelay, maxDelay));

//             // Pick a random egg type
//             GameObject eggPrefab = eggPrefabs[Random.Range(0, eggPrefabs.Length)];

//             // Drop the egg just below the bird
//             Vector3 dropPosition = transform.position - new Vector3(0, dropOffsetY, 0);
//             Instantiate(eggPrefab, dropPosition, Quaternion.identity);
//         }
//     }
// }


using System.Collections;
using UnityEngine;

public class SmartBirdSpawner : MonoBehaviour
{
    [Header("Egg Options")]
    public GameObject[] eggPrefabs;      // all types of eggs (normal, golden, bomb)

    [Header("Timing Settings")]
    public float minDelay = 1.0f;        // shortest delay between drops
    public float maxDelay = 3.5f;        // longest delay between drops

    [Header("Drop Settings")]
    public float dropOffsetY = 0.5f;     // how far below the bird eggs appear

    [Header("Fall Speed Settings")]
    public float baseFallSpeed = 2f;         // starting fall speed
    public float maxFallSpeed = 8f;          // cap speed
    public float speedIncreaseRate = 0.05f;  // how quickly it increases after 15s
    public float speedIncreaseDelay = 15f;   // 🕒 wait this many seconds before speeding up

    private float currentFallSpeed;
    private bool isSpawning = true;
    private float elapsedTime = 0f;

    void Start()
    {
        currentFallSpeed = baseFallSpeed;
        StartCoroutine(LayEggs());
    }

    void Update()
    {
        elapsedTime += Time.deltaTime;

        // 🟢 Start increasing fall speed only AFTER 15 seconds
        if (elapsedTime > speedIncreaseDelay)
        {
            float timeSinceIncrease = elapsedTime - speedIncreaseDelay;
            currentFallSpeed = Mathf.Min(baseFallSpeed + (timeSinceIncrease * speedIncreaseRate), maxFallSpeed);
        }
    }

    IEnumerator LayEggs()
    {
        while (isSpawning)
        {
            yield return new WaitForSeconds(Random.Range(minDelay, maxDelay));

            GameObject eggPrefab = eggPrefabs[Random.Range(0, eggPrefabs.Length)];
            Vector3 dropPosition = transform.position - new Vector3(0, dropOffsetY, 0);
            GameObject newEgg = Instantiate(eggPrefab, dropPosition, Quaternion.identity);

            // 🟢 Apply current fall speed to the egg
            Rigidbody2D rb = newEgg.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.gravityScale = currentFallSpeed;
            }
        }
    }
}
