
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Player")]
    public PlayerController player;
    public float startDelay = 3f;
    public float resultDelay = 2f;

    [Tooltip("When hearts reach 0, restart the game (score, hearts and questions) instead of stopping.")]
    public bool restartOnGameOver = true;

    [Header("Game Rules")]
    public int lives = 3;
    public int targetScore = 15;

    [Header("Game UI")]
    public TMP_Text scoreText;
    public TMP_Text livesText;
    public TMP_Text difficultyText;

    [Tooltip("Build the new runtime HUD (score, progress, hearts) and hide the old text fields.")]
    public bool useNewHud = true;

    [Header("Result Panels")]
    public GameObject winPanel;
    public GameObject gameOverPanel;
    public TMP_Text winScoreText;
    public TMP_Text overScoreText;
    public TMP_Text bestScoreText;

    private int score = 0;
    private int maxLives;
    private bool gameEnded = false;

    public bool IsGameEnded => gameEnded;
    public int Score => score;
    public int Lives => lives;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        Time.timeScale = 1f;

        Debug.Log("GameManager: Awake completed.");
    }

    private void Start()
    {
        score = 0;
        lives = Mathf.Max(1, lives);
        maxLives = lives;

        gameEnded = false;

        if (winPanel != null)
            winPanel.SetActive(false);

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        if (useNewHud)
        {
            GameHud.Create();

            // The new HUD replaces the old score / lives labels.
            if (scoreText != null) scoreText.gameObject.SetActive(false);
            if (livesText != null) livesText.gameObject.SetActive(false);
            if (difficultyText != null) difficultyText.gameObject.SetActive(false);
        }

        UpdateUI();

        StartCoroutine(BeginGame());
    }

    private IEnumerator BeginGame()
    {
        Debug.Log("GameManager: Waiting to start...");

        yield return new WaitForSeconds(startDelay);

        Debug.Log("GameManager: Starting player.");

        if (player != null)
        {
            player.StartRun();
        }
        else
        {
            Debug.LogWarning(
                "GameManager: Player reference is missing!"
            );
        }

        Debug.Log(
            "GameManager: RandomQuestionManager Instance = " +
            (RandomQuestionManager.Instance == null
                ? "NULL"
                : "FOUND")
        );

        if (RandomQuestionManager.Instance != null)
        {
            Debug.Log("GameManager: Starting random questions.");

            RandomQuestionManager.Instance.StartRandomQuestions();
        }
        else
        {
            Debug.LogError(
                "GameManager: RandomQuestionManager Instance is NULL!"
            );
        }
    }

    // Convert English numbers into Khmer numerals
    public static string ToKhmer(int number)
    {
        string result = "";

        string[] khmerNumbers =
        {
            "០", "១", "២", "៣", "៤",
            "៥", "៦", "៧", "៨", "៩"
        };

        foreach (char digit in number.ToString())
        {
            if (digit >= '0' && digit <= '9')
                result += khmerNumbers[digit - '0'];
            else
                result += digit;
        }

        return result;
    }

    // Called by MathQuizManager or answer gates
    public void OnAnswer(bool correct)
    {
        if (gameEnded) return;

        if (correct)
        {
            score++;

            if (score >= targetScore)
            {
                Win();
                return;
            }

            UpdateUI();
        }
        else
        {
            LoseLife();
        }
    }

    public void onObstacleHit()
    {
        if (gameEnded) return;

        LoseLife();
    }

    private void LoseLife()
    {
        lives--;

        if (lives <= 0)
        {
            lives = 0;
            GameOver();
            return;
        }

        UpdateUI();
    }

    // Difficulty progression
    public string GetDifficulty()
    {
        return "Khmer Knowledge";
    }

    private void UpdateUI()
    {
        if (GameHud.Instance != null)
            GameHud.Instance.Refresh(score, targetScore, lives, maxLives);

        if (scoreText != null)
            scoreText.text = "Score: " + ToKhmer(score);

        if (livesText != null)
            livesText.text = "Lives: " + ToKhmer(lives);

        if (difficultyText != null)
            difficultyText.text = GetDifficulty();
    }

    private void Win()
    {
        gameEnded = true;

        SaveBest();
        UpdateUI();

        if (player != null)
            player.Win();

        StartCoroutine(ShowResult(true));
    }

    private void GameOver()
    {
        gameEnded = true;

        SaveBest();
        UpdateUI();

        if (player != null)
            player.Lose();

        StartCoroutine(ShowResult(false));
    }

    private IEnumerator ShowResult(bool won)
    {
        yield return new WaitForSeconds(resultDelay);

        // No hearts left: start again from the first question.
        if (!won && restartOnGameOver)
        {
            Retry();
            yield break;
        }

        if (won)
        {
            if (winScoreText != null)
                winScoreText.text = "Score: " + ToKhmer(score);

            if (winPanel != null)
                winPanel.SetActive(true);
        }
        else
        {
            if (overScoreText != null)
                overScoreText.text = "Score: " + ToKhmer(score);

            if (bestScoreText != null)
            {
                bestScoreText.text =
                    "Best: " +
                    ToKhmer(PlayerPrefs.GetInt("BestScore", 0));
            }

            if (gameOverPanel != null)
                gameOverPanel.SetActive(true);
        }

        Time.timeScale = 0f;
    }

    private void SaveBest()
    {
        int currentBest = PlayerPrefs.GetInt("BestScore", 0);

        if (score > currentBest)
        {
            PlayerPrefs.SetInt("BestScore", score);
            PlayerPrefs.Save();
        }
    }

    // Retry current scene
    public void Retry()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }

    // Return to MainMenu scene
    public void Menu()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene("MainMenuScene");
    }
}
