// using UnityEngine;
// using TMPro;

// public class ScoreManager : MonoBehaviour
// {
//     public static ScoreManager Instance;  // easy global access
//     public TMP_Text scoreText;             // drag your ScoreText here in Inspector
//     private int score = 0;

//     void Awake()
//     {
//         Instance = this;
//     }

//     void Start()
//     {
//         UpdateScoreUI();
//     }

//     public void AddScore(int points)
//     {
//         score += points;
//         UpdateScoreUI();
//     }

//     private void UpdateScoreUI()
//     {
//         if (scoreText != null)
//             scoreText.text = "Score: " + score;
//     }
// }

using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance;
    public TMP_Text scoreText;
    private int score = 0;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        UpdateScoreUI();
    }

    public void AddScore(int points)
    {
        score += points;
        UpdateScoreUI();
    }

    private void UpdateScoreUI()
    {
        if (scoreText != null)
            scoreText.text = "Score: " + score;
        else
            Debug.LogWarning("Score Text is not assigned in the Inspector!");
    }
}
