using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class GameManager : MonoBehaviour
{
    float score = 0f;
    bool isGameOver = false;

    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI gameOverText;
    public TextMeshProUGUI restartHintText;  // optional: "Press SPACE to restart"

    void Start()
    {
        if (gameOverText != null)      gameOverText.gameObject.SetActive(false);
        if (restartHintText != null)   restartHintText.gameObject.SetActive(false);
    }

    public void GameOver()
    {
        if (isGameOver) return;   // prevent calling twice on same frame

        isGameOver = true;
        Time.timeScale = 0f;

        // Save best score using PlayerPrefs
        int currentScore = Mathf.FloorToInt(score);
        int best = PlayerPrefs.GetInt("BestScore", 0);
        if (currentScore > best)
        {
            best = currentScore;
            PlayerPrefs.SetInt("BestScore", best);
            PlayerPrefs.Save();
        }

        if (gameOverText != null)
        {
            gameOverText.gameObject.SetActive(true);
            gameOverText.text = $"GAME OVER!\nScore: {currentScore}  |  Best: {best}";
        }

        if (restartHintText != null)
        {
            restartHintText.gameObject.SetActive(true);
        }
    }

    void Update()
    {
        if (!isGameOver)
        {
            score += Time.deltaTime;
            if (scoreText != null)
                scoreText.text = "Score: " + Mathf.FloorToInt(score).ToString();
        }
        else
        {
            // Wait for Space to restart
            if (Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                RestartGame();
            }
        }
    }

    void RestartGame()
    {
        Time.timeScale = 1f;
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
    }
}