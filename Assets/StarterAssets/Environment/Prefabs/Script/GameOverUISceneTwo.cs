using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverUISceneTwo : MonoBehaviour
{
    void Update()
    {
        // Check if Space is pressed while game over panel is active
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Respawn();
        }
    }

    public void Respawn()
    {
        Debug.Log("Space pressed - Respawning in SceneTwo...");
        Time.timeScale = 1f;  // Reset time scale
        SceneManager.LoadScene("SceneTwo");  // Reload SceneTwo
    }
}