
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class MathQuizManager : MonoBehaviour
{
    [Header("Question UI")]
    [SerializeField] private TMP_Text questionText;
    [SerializeField] private TMP_Text feedbackText;

    [Header("Answer Buttons")]
    [SerializeField] private Button[] answerButtons;

    private int correctAnswer;

    private void Start()
    {
        GenerateQuestion();
    }

    public void GenerateQuestion()
    {
        if (GameManager.Instance == null)
        {
            Debug.LogError("GameManager is missing!");
            return;
        }

        if (GameManager.Instance.IsGameEnded)
            return;

        if (questionText == null)
        {
            Debug.LogError("Question Text is not assigned!");
            return;
        }

        if (answerButtons == null || answerButtons.Length < 2)
        {
            Debug.LogError("Assign at least two answer buttons!");
            return;
        }

        string difficulty = GameManager.Instance.GetDifficulty();

        int number1;
        int number2;

        if (difficulty == "Addition")
        {
            number1 = Random.Range(1, 10);
            number2 = Random.Range(1, 10);

            correctAnswer = number1 + number2;

            questionText.text =
                GameManager.ToKhmer(number1) + " + " +
                GameManager.ToKhmer(number2) + " = ?";
        }
        else if (difficulty == "Subtraction")
        {
            number1 = Random.Range(10, 50);
            number2 = Random.Range(1, number1 + 1);

            correctAnswer = number1 - number2;

            questionText.text =
                GameManager.ToKhmer(number1) + " - " +
                GameManager.ToKhmer(number2) + " = ?";
        }
        else
        {
            number1 = Random.Range(2, 13);
            number2 = Random.Range(2, 13);

            correctAnswer = number1 * number2;

            questionText.text =
                GameManager.ToKhmer(number1) + " × " +
                GameManager.ToKhmer(number2) + " = ?";
        }

        GenerateAnswerOptions();
    }

    private void GenerateAnswerOptions()
    {
        int correctIndex = Random.Range(0, answerButtons.Length);

        List<int> answers = new List<int>();

        for (int i = 0; i < answerButtons.Length; i++)
        {
            if (answerButtons[i] == null)
            {
                Debug.LogError("An answer button is not assigned!");
                return;
            }

            int answer;

            if (i == correctIndex)
            {
                answer = correctAnswer;
            }
            else
            {
                do
                {
                    answer = correctAnswer + Random.Range(-10, 11);
                }
                while (answer < 0 ||
                       answer == correctAnswer ||
                       answers.Contains(answer));
            }

            answers.Add(answer);

            TMP_Text buttonText =
                answerButtons[i].GetComponentInChildren<TMP_Text>();

            if (buttonText == null)
            {
                Debug.LogError("Button is missing TMP text!");
                continue;
            }

            buttonText.text = GameManager.ToKhmer(answer);

            answerButtons[i].onClick.RemoveAllListeners();

            int selectedAnswer = answer;

            answerButtons[i].onClick.AddListener(
                () => OnAnswerSelected(selectedAnswer)
            );

            answerButtons[i].interactable = true;
        }
    }

    private void OnAnswerSelected(int selectedAnswer)
    {
        if (GameManager.Instance == null)
            return;

        if (GameManager.Instance.IsGameEnded)
            return;

        bool correct = selectedAnswer == correctAnswer;

        if (feedbackText != null)
        {
            feedbackText.text = correct ? "Correct!" : "Incorrect!";
        }

        // Send answer result to the main GameManager
        GameManager.Instance.OnAnswer(correct);

        // Generate another question if the game is continuing
        if (!GameManager.Instance.IsGameEnded)
        {
            GenerateQuestion();
        }
    }
}
