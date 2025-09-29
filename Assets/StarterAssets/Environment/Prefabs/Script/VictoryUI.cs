using UnityEngine;
using UnityEngine.SceneManagement;

public class VictoryUI : MonoBehaviour
{
    void Update()
    {
        // Check if Space is pressed while victory panel is active
        if (Input.GetKeyDown(KeyCode.Space))
        {
            RestartGame();
        }
    }

    public void RestartGame()
    {
        Debug.Log("Space pressed - Restarting game...");
        Time.timeScale = 1f;  // Reset time scale
        SceneManager.LoadScene("SampleScene");
    }
}