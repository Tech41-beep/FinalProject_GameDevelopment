
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GateQuestionManager : MonoBehaviour
{
    public static GateQuestionManager Instance { get; private set; }

    [Header("Khmer Font")]
    public Font khmerSourceFont;
    public TMP_FontAsset khmerFont;

    [Header("Answer Gates")]
    public MathAnswerGate[] gates = new MathAnswerGate[3];
    public float gateSpacing = 3.33f;
    public Vector3 gateSize = new Vector3(3f, 3.5f, 0.4f);
    [Tooltip("Gate width as a share of the lane width. Lower = bigger gap between gates.")]
    [Range(0.5f, 1f)] public float gateWidthPercent = 0.75f;

    [Header("Player")]
    public bool alignToPlayerLanes = true;
    public bool respawnAhead = true;
    public float aheadDistance = 50f;

    [Header("True / False")]
    public Color blockerColor = new Color(0.75f, 0.2f, 0.2f);
    public float blockerHeight = 2f;

    [Header("Feedback")]
    public string correctMessage = "ត្រឹមត្រូវ!";
    public string wrongMessage = "ខុសហើយ!";
    public float resultShowSeconds = 0.8f;
    public bool showRightGateWhenWrong = true;

    [Header("Progress")]
    public int score;
    public int questionsAsked;

    public GateQuestion Current { get; private set; }

    private readonly List<int> questionDeck = new List<int>();
    private readonly List<int> trueFalseDeck = new List<int>();

    private PlayerController playerController;
    private Transform player;
    private Renderer road;
    private float[] laneX;
    private GameObject blocker;

    private bool finished;
    private bool hasSubmittedCurrentQuestion;

    private static GameHud Hud => GameHud.Create();

    private bool GameEnded =>
        GameManager.Instance != null &&
        GameManager.Instance.IsGameEnded;

    // INITIALIZATION

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        FindPlayer();
        ResolveFont();
        CreateGates();
        AlignToLanes();
        SetGatesActive(false);
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    private void FindPlayer()
    {
        playerController = FindFirstObjectByType<PlayerController>();

        if (playerController != null)
        {
            player = playerController.transform;
            road = playerController.road;
            laneX = playerController.LaneX;
        }
        else
        {
            GameObject go = GameObject.FindGameObjectWithTag("Player");

            if (go != null)
                player = go.transform;
        }
    }

    private void ResolveFont()
    {
        if (!KhmerFont.HasKhmer(khmerFont))
            khmerFont = KhmerFont.Get(khmerSourceFont);

        if (khmerFont == null)
            Debug.LogWarning("Khmer font not found.");
    }

    // CREATE AND POSITION THREE GATES

    public void CreateGates()
    {
        if (gates == null || gates.Length != 3)
            gates = new MathAnswerGate[3];

        for (int i = 0; i < 3; i++)
        {
            if (gates[i] != null) continue;

            GameObject go = new GameObject("AnswerGate_" + (i + 1));
            go.transform.SetParent(transform, false);

            MathAnswerGate gate = go.AddComponent<MathAnswerGate>();
            gate.index = i;
            gates[i] = gate;
        }

        LayoutGates();
    }

    private void LayoutGates()
    {
        for (int i = 0; i < 3; i++)
        {
            if (gates[i] == null) continue;

            gates[i].index = i;

            float x = HasLanes()
                ? laneX[i] - transform.position.x
                : (i - 1) * gateSpacing;

            gates[i].transform.localPosition = new Vector3(x, 0, 0);
            gates[i].Build(gateSize);
        }
    }

    private void AlignToLanes()
    {
        if (!alignToPlayerLanes) return;

        Vector3 position = transform.position;

        if (HasLanes())
        {
            gateSpacing = Mathf.Min(
                Mathf.Abs(laneX[1] - laneX[0]),
                Mathf.Abs(laneX[2] - laneX[1]));

            gateSize.x = gateSpacing * gateWidthPercent;
            position.x = laneX[1];
        }
        else if (road != null)
        {
            gateSpacing = road.bounds.size.x / 3f;
            gateSize.x = gateSpacing * gateWidthPercent;
            position.x = road.bounds.center.x;
        }
        else return;

        transform.position = position;
        LayoutGates();
    }

    private bool HasLanes()
    {
        return laneX != null && laneX.Length >= 3;
    }

    private void MoveAhead()
    {
        if (!respawnAhead || player == null) return;

        float distance = Vector3.Dot(
            player.position - transform.position,
            transform.forward);

        transform.position += transform.forward * (distance + aheadDistance);
    }

    private void SetGatesActive(bool active)
    {
        foreach (MathAnswerGate gate in gates)
        {
            if (gate != null)
                gate.gameObject.SetActive(active);
        }
    }

    // MULTIPLE-CHOICE QUESTIONS

    public void ShowNextQuestion()
    {
        if (finished || GameEnded) return;

        hasSubmittedCurrentQuestion = false;
        ClearBlockedLane();

        NextQuestion();
        MoveAhead();
        SetGatesActive(true);
    }

    private void NextQuestion()
    {
        Current = NextBankQuestion();

        if (Current == null)
        {
            Debug.LogError("No Khmer questions available.");
            return;
        }

        questionsAsked++;

        string[] letters = new string[3];

        for (int i = 0; i < 3; i++)
        {
            letters[i] = MathAnswerGate.LetterFor(i);

            if (gates[i] != null)
                gates[i].SetAnswer(Current.answers[i], khmerFont, letters[i]);
        }

        if (Hud != null)
            Hud.ShowQuestion(Current.Text, letters, Current.answers);
    }

    // TRUE / FALSE QUESTIONS

    public void ShowTrueFalseQuestion()
    {
        if (finished || GameEnded) return;

        var entry = NextTrueFalseEntry();

        if (entry == null)
        {
            Debug.LogError("No True / False questions available.");
            return;
        }

        hasSubmittedCurrentQuestion = false;

        int blockedLane = PickBlockedLane();

        List<int> openLanes = new List<int>();

        for (int i = 0; i < 3; i++)
        {
            if (i != blockedLane)
                openLanes.Add(i);
        }

        bool trueOnLeft = Random.Range(0, 2) == 0;

        int trueLane = trueOnLeft ? openLanes[0] : openLanes[1];
        int falseLane = trueOnLeft ? openLanes[1] : openLanes[0];

        Current = new GateQuestion
        {
            text = entry.statement,
            answers = new string[3],
            correctIndex = entry.isTrue ? trueLane : falseLane
        };

        Current.answers[trueLane] = KhmerTrueFalseBank.TrueLabel;
        Current.answers[falseLane] = KhmerTrueFalseBank.FalseLabel;

        questionsAsked++;

        string[] letters = new string[3];
        letters[openLanes[0]] = MathAnswerGate.LetterFor(0);
        letters[openLanes[1]] = MathAnswerGate.LetterFor(1);

        if (Hud != null)
            Hud.ShowQuestion(Current.Text, letters, Current.answers);

        MoveAhead();

        for (int i = 0; i < 3; i++)
        {
            if (gates[i] == null) continue;

            bool isOpen = i != blockedLane;
            gates[i].gameObject.SetActive(isOpen);

            if (isOpen)
                gates[i].SetAnswer(Current.answers[i], khmerFont, letters[i]);
        }

        ShowBlocker(blockedLane);
    }

    private int PickBlockedLane()
    {
        int lane = playerController != null ? playerController.Lane : 1;

        if (lane == 0) return 2;
        if (lane == 2) return 0;

        return Random.Range(0, 2) == 0 ? 0 : 2;
    }

    private void ShowBlocker(int lane)
    {
        if (blocker == null)
        {
            blocker = GameObject.CreatePrimitive(PrimitiveType.Cube);
            blocker.name = "LaneBlocker";
            blocker.transform.SetParent(transform, false);

            blocker.GetComponent<Collider>().isTrigger = true;

            Rigidbody body = blocker.AddComponent<Rigidbody>();
            body.isKinematic = true;

            blocker.AddComponent<LaneObstacle>();
            blocker.GetComponent<Renderer>().material.color = blockerColor;
        }

        float x = gates[lane].transform.localPosition.x;

        blocker.transform.localPosition =
            new Vector3(x, blockerHeight / 2f, 0);

        blocker.transform.localScale =
            new Vector3(gateSize.x, blockerHeight, gateSize.x * 0.6f);

        blocker.SetActive(true);
    }

    private void ClearBlockedLane()
    {
        if (blocker != null)
            blocker.SetActive(false);

        if (playerController != null)
            playerController.BlockedLane = -1;
    }

    // RANDOM QUESTION SELECTION

    private int DrawRandomIndex(List<int> deck, int count)
    {
        if (count == 0) return -1;

        if (deck.Count == 0)
        {
            for (int i = 0; i < count; i++)
                deck.Add(i);

            for (int i = deck.Count - 1; i > 0; i--)
            {
                int j = Random.Range(0, i + 1);

                int temp = deck[i];
                deck[i] = deck[j];
                deck[j] = temp;
            }
        }

        int index = deck[deck.Count - 1];
        deck.RemoveAt(deck.Count - 1);

        return index;
    }

    private GateQuestion NextBankQuestion()
    {
        int index = DrawRandomIndex(
            questionDeck,
            KhmerQuestionBank.All.Length);

        return index < 0 ? null : KhmerQuestionBank.Make(index);
    }

    private KhmerTrueFalseBank.Entry NextTrueFalseEntry()
    {
        int index = DrawRandomIndex(
            trueFalseDeck,
            KhmerTrueFalseBank.All.Length);

        return index < 0 ? null : KhmerTrueFalseBank.All[index];
    }

    // ANSWER CHECKING AND FEEDBACK

    public void SubmitAnswer(MathAnswerGate gate)
    {
        if (finished || hasSubmittedCurrentQuestion ||
            Current == null || gate == null || GameEnded)
            return;

        hasSubmittedCurrentQuestion = true;

        bool correct = Current.IsCorrect(gate.index);

        AudioManager.PlaySound(correct ? "correct" : "wrong");

        // Selected gate: green if correct, red if wrong.
        gate.ShowResult(correct);

        // Show the correct gate in green after a wrong answer.
        if (!correct && showRightGateWhenWrong)
        {
            int right = Current.correctIndex;

            if (right >= 0 && right < gates.Length &&
                gates[right] != null && gates[right].gameObject.activeSelf)
            {
                gates[right].ShowResult(true);
            }
        }

        if (GameManager.Instance != null)
            GameManager.Instance.OnAnswer(correct);
        else if (correct)
            score++;

        if (Hud != null)
            Hud.ShowFeedback(
                correct ? correctMessage : wrongMessage,
                correct);

        ClearBlockedLane();

        StartCoroutine(HideGatesAfter(
            resultShowSeconds, questionsAsked));

        if (GameEnded)
        {
            finished = true;

            if (Hud != null)
                Hud.HideQuestion();

            return;
        }

        if (RandomQuestionManager.Instance != null)
            RandomQuestionManager.Instance.QuestionFinished();
    }

    // OBSTACLE COLLISION

    public void HitObstacle()
    {
        if (finished || hasSubmittedCurrentQuestion || GameEnded)
            return;

        hasSubmittedCurrentQuestion = true;

        AudioManager.PlaySound("hit");

        if (GameManager.Instance != null)
            GameManager.Instance.onObstacleHit();

        if (Hud != null)
            Hud.ShowFeedback(wrongMessage, false);

        ClearBlockedLane();
        SetGatesActive(false);

        if (GameEnded)
        {
            finished = true;

            if (Hud != null)
                Hud.HideQuestion();
        }
        else if (RandomQuestionManager.Instance != null)
        {
            RandomQuestionManager.Instance.QuestionFinished();
        }
    }

    // HIDE GATES AFTER FEEDBACK

    private IEnumerator HideGatesAfter(float seconds, int questionNumber)
    {
        yield return new WaitForSeconds(seconds);

        // Do not hide gates  belonging to a newer question.
        if (questionNumber != questionsAsked)
            yield break;

        SetGatesActive(false);
    }
}
