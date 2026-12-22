
using UnityEngine;

public class RandomQuestionManager : MonoBehaviour
{
    public static RandomQuestionManager Instance { get; private set; }

    [Header("Question Managers")]
    [SerializeField] private GateQuestionManager multipleChoiceManager;
    [SerializeField] private float nextQuestionDelay = 2f;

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

        if (multipleChoiceManager == null)
            multipleChoiceManager = GateQuestionManager.Instance;

        if (multipleChoiceManager == null)
        {
            Debug.LogError(
                "RandomQuestionManager: Assign the GateQuestionManager in the Inspector!",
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
            // True / false is shown on the road like multiple choice:
            // two answer gates and one lane blocked by a cube.
            Debug.Log("Selected: True / False");
            multipleChoiceManager.ShowTrueFalseQuestion();
        }
    }

     public void QuestionFinished()
    {
        CancelInvoke(nameof(ShowDelayedQuestion));
        Invoke(nameof(ShowDelayedQuestion), nextQuestionDelay);
    }

    private void ShowDelayedQuestion()
    {
        isSelectingQuestion = false;
        ShowRandomQuestion();
    }
}
