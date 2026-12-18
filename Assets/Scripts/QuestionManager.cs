using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class QuestionManager : MonoBehaviour
{
    [System.Serializable]
    public class Question
    {
        [TextArea(2, 4)]
        public string questionText;

        public bool correctAnswer;
    }

    [Header("Question Data")]
    [SerializeField] private List<Question> questions = new List<Question>();

    [Header("UI References")]
    [SerializeField] private GameObject questionPanel;

    [SerializeField] private TMP_Text questionText;
    [SerializeField] private TMP_Text feedbackText;
    [SerializeField] private Button trueButton;
    [SerializeField] private Button falseButton;
    [SerializeField] private Button continueButton;

    private readonly List<Question> questionOrder = new List<Question>();
    private int currentQuestionIndex;
    private bool isQuestionOpen;
    private bool hasAnswered;
    private bool gameWasPausedBeforeQuestion;
    private bool lastAnswerCorrect;
    private void Awake()
    {
        if (questionPanel != null)
            questionPanel.SetActive(false);

        if (continueButton != null)
            continueButton.gameObject.SetActive(false);

        if (trueButton != null)
            trueButton.onClick.AddListener(() => SubmitAnswer(true));

        if (falseButton != null)
            falseButton.onClick.AddListener(() => SubmitAnswer(false));

        if (continueButton != null)
            continueButton.onClick.AddListener(ContinueGame);

        BuildQuestionOrder();
    }

    private void OnDestroy()
    {
        if (trueButton != null)
            trueButton.onClick.RemoveAllListeners();

        if (falseButton != null)
            falseButton.onClick.RemoveAllListeners();

        if (continueButton != null)
            continueButton.onClick.RemoveAllListeners();
    }

    private void BuildQuestionOrder()
    {
        questionOrder.Clear();
        questionOrder.AddRange(questions);

        // Shuffle the questions so they appear in a random order without repeats.
        for (int i = questionOrder.Count - 1; i > 0; i--)
        {
            int randomIndex = Random.Range(0, i + 1);
            Question temp = questionOrder[i];
            questionOrder[i] = questionOrder[randomIndex];
            questionOrder[randomIndex] = temp;
        }

        currentQuestionIndex = 0;
    }

    public void ShowNextQuestion()
    {
        if (isQuestionOpen)
            return;

        if (currentQuestionIndex >= questionOrder.Count)
        {
            Debug.Log("All questions have been answered.");
            return;
        }

        if (!AreReferencesAssigned())
            return;

        gameWasPausedBeforeQuestion = Time.timeScale == 0f;
        Time.timeScale = 0f;

        Question question = questionOrder[currentQuestionIndex];

        questionText.text = question.questionText;
        feedbackText.text = string.Empty;

        trueButton.interactable = true;
        falseButton.interactable = true;
        trueButton.gameObject.SetActive(true);
        falseButton.gameObject.SetActive(true);
        continueButton.gameObject.SetActive(false);

        hasAnswered = false;
        isQuestionOpen = true;
        questionPanel.SetActive(true);
    }

  
private void SubmitAnswer(bool selectedAnswer)
{
    if (!isQuestionOpen || hasAnswered)
        return;

    hasAnswered = true;

    Question question = questionOrder[currentQuestionIndex];

    bool isCorrect = selectedAnswer == question.correctAnswer;
    lastAnswerCorrect = isCorrect;

    if (isCorrect)
    {
        feedbackText.text = "CORRECT! Great job!";
        feedbackText.color = Color.green;
    }
    else
    {
        feedbackText.text = question.correctAnswer
            ? "WRONG ANSWER! The correct answer is TRUE."
            : "WRONG ANSWER! The correct answer is FALSE.";

        feedbackText.color = Color.red;
    }

    trueButton.interactable = false;
    falseButton.interactable = false;

    continueButton.gameObject.SetActive(true);
}


    private void ContinueGame()
    {
        if (!isQuestionOpen || !hasAnswered)
            return;

        currentQuestionIndex++;
        isQuestionOpen = false;
        questionPanel.SetActive(false);

        // Restore the time scale that was active before the question appeared.
        Time.timeScale = gameWasPausedBeforeQuestion ? 0f : 1f;

        if (GameManager.Instance != null)
            GameManager.Instance.OnAnswer(lastAnswerCorrect);
    }

    private bool AreReferencesAssigned()
    {
        if (questionPanel == null || questionText == null || feedbackText == null ||
            trueButton == null || falseButton == null || continueButton == null)
        {
            Debug.LogError(
                "QuestionManager: Assign all UI references in the Inspector before playing.",
                this);
            return false;
        }

        return true;
    }

    // Optional: call this from another script if you want to replay the quiz.
    public void RestartQuestions()
    {
        BuildQuestionOrder();
    }
}
