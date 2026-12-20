
using UnityEngine;

public class RandomQuestionManager : MonoBehaviour
{
    public static RandomQuestionManager Instance { get; private set; }

    [Header("Question Managers")]
    [SerializeField] private GateQuestionManager multipleChoiceManager;
    [SerializeField] private QuestionManager trueFalseManager;

    private bool isSelectingQuestion;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public void StartRandomQuestions()
    {
        isSelectingQuestion = false;
        ShowRandomQuestion();
    }

    public void ShowRandomQuestion()
    {
        if (isSelectingQuestion)
            return;

        if (GameManager.Instance != null &&
            GameManager.Instance.IsGameEnded)
            return;

        if (multipleChoiceManager == null || trueFalseManager == null)
        {
            Debug.LogError(
                "RandomQuestionManager: Assign both question managers in the Inspector!",
                this);
            return;
        }

        isSelectingQuestion = true;

        bool showMultipleChoice = Random.Range(0, 2) == 0;

        if (showMultipleChoice)
        {
            Debug.Log("Selected: Multiple Choice");
            multipleChoiceManager.ShowNextQuestion();
        }
        else
        {
            Debug.Log("Selected: True / False");
            trueFalseManager.ShowNextQuestion();
        }
    }

    public void QuestionFinished()
    {
        isSelectingQuestion = false;

        if (GameManager.Instance != null &&
            GameManager.Instance.IsGameEnded)
            return;

        ShowRandomQuestion();
    }
}
