using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Manages game logic: score tracking, game over state, and scene reloading.
/// </summary>
public class LogicScript : MonoBehaviour
{
    [Header("UI References")]
    public TMP_Text scoreText;
    public GameObject gameOverScreen;

    private int playerScore = 0;

    void Start()
    {
        // Make sure the game over screen is hidden at the start
        gameOverScreen.SetActive(false);
    }

    /// <summary>
    /// Adds the given amount to the player's score and updates the UI.
    /// </summary>
    public void addScore(int scoreToAdd)
    {
        playerScore += scoreToAdd;
        scoreText.text = playerScore.ToString();
    }

    /// <summary>
    /// Reloads the current scene and resumes time to restart the game.
    /// </summary>
    public void restartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    /// <summary>
    /// Displays the game over screen and pauses the game.
    /// </summary>
    public void gameOver()
    {
        gameOverScreen.SetActive(true);
        Time.timeScale = 0f;
    }
}