using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManagerSceneTwo : MonoBehaviour
{
    public static GameManagerSceneTwo Instance;

    [Header("UI")]
    public TextMeshProUGUI scoreText;
    public GameObject victoryPanel;  // Victory screen

    [Header("Level Settings")]
    public int scoreToWin = 4;  // Coins needed to win

    private int score = 0;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        UpdateScoreUI();
        
        // Make sure victory panel is hidden at start
        if (victoryPanel != null)
        {
            victoryPanel.SetActive(false);
        }
    }

    public void AddScore(int amount)
    {
        score += amount;
        UpdateScoreUI();

        // Check if player won
        if (score >= scoreToWin)
        {
            ShowVictory();
        }
    }

    void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            scoreText.text = "Score: " + score;
        }
    }

    void ShowVictory()
    {
        Debug.Log("Victory! Level Complete!");
        Time.timeScale = 0f;  // Pause the game
        
        if (victoryPanel != null)
        {
            victoryPanel.SetActive(true);
        }
    }
}