// using UnityEngine;

// public class PlayButtonController : MonoBehaviour
// {
//     public GameObject playCanvas;  // link your canvas here
//     private SmartBirdSpawner[] allBirds;

//     void Start()
//     {
//         // Find all birds that can spawn eggs
//         allBirds = FindObjectsOfType<SmartBirdSpawner>();

//         // Pause game until player clicks Play
//         Time.timeScale = 0f;
//     }

//     // This function runs when player clicks Play
//     public void StartGame()
//     {
//         // Hide the Play button and resume the game
//         playCanvas.SetActive(false);
//         Time.timeScale = 1f;

//         // Start all bird egg spawning
//         foreach (SmartBirdSpawner bird in allBirds)
//         {
//             bird.StartSpawning();
//         }
//     }
// }


using UnityEngine;

public class PlayButtonController : MonoBehaviour
{
    public GameObject playCanvas;  // drag your PlayCanvas here in Inspector

    void Start()
    {
        // Pause the game when it starts
        Time.timeScale = 0f;
    }

    // This runs when Play button is clicked
    public void StartGame()
    {
        // Hide the Play button
        playCanvas.SetActive(false);

        // Resume the game
        Time.timeScale = 1f;

        Debug.Log("🎮 Game Started!");
    }
}

