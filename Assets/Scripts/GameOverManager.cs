// // // using UnityEngine;

// // // public class GameOverManager : MonoBehaviour
// // // {
// // //     // Start is called once before the first execution of Update after the MonoBehaviour is created
// // //     void Start()
// // //     {
        
// // //     }

// // //     // Update is called once per frame
// // //     void Update()
// // //     {
        
// // //     }
// // // }


// // using UnityEngine;
// // using UnityEngine.SceneManagement;
// // using System.Collections;

// // public class GameOverManager : MonoBehaviour
// // {
// //     public static GameOverManager Instance;
// //     public GameObject gameOverCanvas;
// //     public GameObject gameOverButton;
// //     public GameObject replayButton;
// //     public GameObject exitButton;

// //     void Awake()
// //     {
// //         Instance = this;
// //     }

// //     // Called when spoiled egg is caught
// //     public void GameOver()
// //     {
// //         Time.timeScale = 0f; // stop time
// //         gameOverCanvas.SetActive(true);
// //         gameOverButton.SetActive(true);
// //         replayButton.SetActive(false);
// //         exitButton.SetActive(false);

// //         // Run delayed buttons
// //         StartCoroutine(ShowEndOptions());
// //     }

// //     IEnumerator ShowEndOptions()
// //     {
// //         yield return new WaitForSecondsRealtime(5f); // wait 5 seconds (even if game paused)

// //         // Hide the main GameOver button and show others
// //         gameOverButton.SetActive(false);
// //         replayButton.SetActive(true);
// //         exitButton.SetActive(true);
// //     }

// //     public void ReplayGame()
// //     {
// //         Time.timeScale = 1f;
// //         SceneManager.LoadScene(SceneManager.GetActiveScene().name);
// //     }

// //     public void ExitGame()
// //     {
// //         Debug.Log("Exiting game...");
// //         Application.Quit();
// //     }
// // }


// using UnityEngine;
// using UnityEngine.SceneManagement;
// using System.Collections;

// public class GameOverManager : MonoBehaviour
// {
//     public static GameOverManager Instance;
//     public GameObject gameOverCanvas;
//     public GameObject gameOverButton;
//     public GameObject replayButton;
//     public GameObject exitButton;

//     void Awake()
//     {
//         Instance = this;

//         // 🟢 Ensure all Game Over UI elements are hidden at start
//         if (gameOverCanvas != null) gameOverCanvas.SetActive(false);
//         if (replayButton != null) replayButton.SetActive(false);
//         if (exitButton != null) exitButton.SetActive(false);
//     }

//     // Called when spoiled egg is caught
//     public void GameOver()
//     {
//         Time.timeScale = 0f; // stop time
//         gameOverCanvas.SetActive(true);

//         // 🟥 At game over: show only the Game Over button
//         gameOverButton.SetActive(true);
//         replayButton.SetActive(false);
//         exitButton.SetActive(false);

//         // Start the delayed transition
//         StartCoroutine(ShowEndOptions());
//     }

//     IEnumerator ShowEndOptions()
//     {
//         // Wait for 5 seconds in real time
//         yield return new WaitForSecondsRealtime(5f);

//         // Hide Game Over button, show Replay and Exit
//         gameOverButton.SetActive(false);
//         replayButton.SetActive(true);
//         exitButton.SetActive(true);
//     }

//     public void ReplayGame()
//     {
//         Time.timeScale = 1f;
//         SceneManager.LoadScene(SceneManager.GetActiveScene().name);
//     }

//     public void ExitGame()
//     {
//         Debug.Log("Exiting game...");
//         Application.Quit();
//     }
// }


using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverManager : MonoBehaviour
{
    public static GameOverManager Instance;

    [Header("UI Elements")]
    public GameObject gameOverCanvas;  // parent canvas
    public GameObject gameOverButton;  // main "Game Over" button
    public GameObject replayButton;    // "Replay" button
    public GameObject exitButton;      // "Exit" button

    void Awake()
    {
        Instance = this;
    }

    // 🔴 Called when spoiled egg (or losing condition) happens
    public void GameOver()
    {
        // stop time
        Time.timeScale = 0f;

        // show only the Game Over button first
        gameOverCanvas.SetActive(true);
        gameOverButton.SetActive(true);
        replayButton.SetActive(false);
        exitButton.SetActive(false);

        Debug.Log("💀 Game Over triggered! Waiting for player input...");
    }

    // ✅ Called when player clicks on "Game Over" button
    public void OnGameOverButtonClicked()
    {
        // hide Game Over button
        gameOverButton.SetActive(false);

        // show Replay and Exit buttons
        replayButton.SetActive(true);
        exitButton.SetActive(true);

        Debug.Log("🎮 Game Over button clicked — showing Replay and Exit.");
    }

    // 🔁 Replay button logic
    public void ReplayGame()
    {
        Time.timeScale = 1f; // resume game time
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // 🚪 Exit button logic
    public void ExitGame()
    {
        Debug.Log("👋 Exiting game...");
        Application.Quit();
    }
}
