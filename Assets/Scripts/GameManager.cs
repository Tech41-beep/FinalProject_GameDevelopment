using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Player")]
    public PlayerController player;
    public float startDelay = 3f;   // idle time before running
    public float resultDelay = 2f;

    [Header("Game Rules")]
    public int lives = 3;
    public int targetScore = 15;

    [Header("Game UI")]
    public TMP_Text scoreText;
    public TMP_Text livesText;
    public TMP_Text difficultyText;

    [Header("Result Panels")]
    public GameObject winPanel;
    public GameObject gameOverPanel;
    public TMP_Text winScoreText;
    public TMP_Text overScoreText;
    public TMP_Text bestScoreText;
  

    private int score = 0;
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
    }

    private void Start()
    {
        score = 0;
        lives = Mathf.Max(1, lives);

        gameEnded = false;

        if (winPanel != null)
            winPanel.SetActive(false);

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        UpdateUI();
        StartCoroutine(BeginGame());
    }
    private IEnumerator BeginGame()
    {
        yield return new WaitForSeconds(startDelay);

        if (player != null)
            player.StartRun();

        if (RandomQuestionManager.Instance != null)
            RandomQuestionManager.Instance.StartRandomQuestions();
        else
            Debug.LogError("RandomQuestionManager is missing from the scene!");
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
        player.Win();
        StartCoroutine(ShowResult(true));
    }

    private void GameOver()
    {
        gameEnded = true;
        SaveBest();
        UpdateUI();
        player.Lose();
        StartCoroutine(ShowResult(false));
    }

    private IEnumerator ShowResult(bool won)
    {
        yield return new WaitForSeconds(resultDelay);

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
                bestScoreText.text = "Best: " + ToKhmer(PlayerPrefs.GetInt("BestScore", 0));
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
