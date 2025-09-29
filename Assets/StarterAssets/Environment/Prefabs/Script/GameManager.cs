using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("UI")]
    public TextMeshProUGUI scoreText;

    [Header("Level Progression")]
    public int scoreToWin = 4;
    public string nextSceneName = "SceneTwo";

    [Header("Player")]
    public GameObject playerPrefab;  // Assign your Player prefab here

    private int score = 0;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        UpdateScoreUI();
    }

    public void AddScore(int amount)
    {
        score += amount;
        UpdateScoreUI();

        if (score >= scoreToWin)
        {
            LoadNextScene();
        }
    }

    void UpdateScoreUI()
    {
        scoreText.text = "Score: " + score;
    }

    void LoadNextScene()
    {
        Debug.Log("4 coins collected! Loading next scene...");
        Time.timeScale = 1f;
        SceneManager.LoadScene(nextSceneName);
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SpawnPlayer();
    }

    void SpawnPlayer()
{
    GameObject spawnPoint = GameObject.FindGameObjectWithTag("SpawnPoint");
    
    if (spawnPoint != null && playerPrefab != null)
    {
        GameObject existingCamera = GameObject.FindGameObjectWithTag("MainCamera");
        if (existingCamera != null)
        {
            existingCamera.SetActive(false);
            Debug.Log("SceneTwo camera disabled");
        }
        
        // Spawn the player at spawn point
        Instantiate(playerPrefab, spawnPoint.transform.position, spawnPoint.transform.rotation);
        Debug.Log("Player spawned at: " + spawnPoint.transform.position);
        
    }
    else
    {
        if (spawnPoint == null) Debug.LogError("SpawnPoint not found in SceneTwo!");
        if (playerPrefab == null) Debug.LogError("PlayerPrefab not assigned in GameManager!");
    }
}
}