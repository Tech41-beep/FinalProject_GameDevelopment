
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GateQuestionManager : MonoBehaviour
{
    public static GateQuestionManager Instance { get; private set; }

    [Header("Khmer Font")]
    [Tooltip("Drag your Battambang-Regular.ttf font here.")]
    public Font khmerSourceFont;

    [Tooltip("Optional TextMeshPro Khmer font asset (used for the gate letters).")]
    public TMP_FontAsset khmerFont;

    [Header("Gates (Exactly 3)")]
    public MathAnswerGate[] gates = new MathAnswerGate[3];
    public float gateSpacing = 3.33f;
    public Vector3 gateSize = new Vector3(3f, 3.5f, 0.4f);

    [Header("Runner")]
    public bool alignToPlayerLanes = true;
    public bool respawnAhead = true;
    public float aheadDistance = 50f;

    [Header("True / False")]
    [Tooltip("Colour of the cube that blocks the unused lane in true / false questions.")]
    public Color blockerColor = new Color(0.75f, 0.2f, 0.2f, 1f);
    public float blockerHeight = 2f;

    [Header("Messages")]
    public string correctMessage = "ត្រឹមត្រូវ!";
    public string wrongMessage = "ខុសហើយ!";

    [Header("Answer Colours")]
    [Tooltip("How long the gates stay green / red after an answer, in seconds.")]
    public float resultShowSeconds = 0.8f;
    [Tooltip("After a wrong answer, also turn the right gate green.")]
    public bool showRightGateWhenWrong = true;

    [Header("Progress")]
    public int score;
    public int questionsAsked;

    public GateQuestion Current { get; private set; }

    private readonly List<int> deck = new List<int>();
    private readonly List<int> trueFalseDeck = new List<int>();

    private PlayerController playerController;
    private GameObject blocker;

    private Transform player;
    private Renderer road;
    private float[] laneX;

    private bool finished;
    private bool hasSubmittedCurrentQuestion;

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

        // Hide gates until RandomQuestionManager selects multiple choice.
        foreach (var gate in gates)
        {
            if (gate != null)
                gate.gameObject.SetActive(false);
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    private static GameHud Hud => GameHud.Create();

    private void FindPlayer()
    {
        var pc = FindFirstObjectByType<PlayerController>();

        if (pc != null)
        {
            playerController = pc;
            player = pc.transform;
            road = pc.road;
            laneX = pc.LaneX;
            return;
        }

        var go = GameObject.FindGameObjectWithTag("Player");

        if (go != null)
            player = go.transform;
    }

    private void ResolveFont()
    {
        // Static SDF assets (or LiberationSans) have no Khmer glyphs and
        // render boxes; use the shared dynamic Khmer font instead.
        if (!KhmerFont.HasKhmer(khmerFont))
            khmerFont = KhmerFont.Get(khmerSourceFont);

        if (khmerFont == null)
            Debug.LogWarning("GateQuestionManager: No Khmer font found.", this);
    }

    [ContextMenu("Create Gates")]
    public void CreateGates()
    {
        if (gates == null || gates.Length != 3)
            gates = new MathAnswerGate[3];

        for (int i = 0; i < 3; i++)
        {
            if (gates[i] != null) continue;

            var go = new GameObject("AnswerGate_" + (i + 1));

            go.transform.SetParent(transform, false);
            go.transform.localRotation = Quaternion.identity;

            var gate = go.AddComponent<MathAnswerGate>();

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

            // Put each gate exactly on the player's lane X position.
            float x = HasLanes()
                ? laneX[i] - transform.position.x
                : (i - 1) * gateSpacing;

            gates[i].transform.localPosition = new Vector3(x, 0f, 0f);

            gates[i].Build(gateSize);
        }
    }

    private void AlignToLanes()
    {
        if (!alignToPlayerLanes) return;

        Vector3 position = transform.position;

        if (HasLanes())
        {
            // Use the same lane positions the player moves between.
            float lane = Mathf.Min(
                Mathf.Abs(laneX[1] - laneX[0]),
                Mathf.Abs(laneX[2] - laneX[1]));

            gateSpacing = lane;
            gateSize.x = lane * 0.92f;
            position.x = laneX[1];
        }
        else if (road != null)
        {
            float lane = road.bounds.size.x / 3f;

            gateSpacing = lane;
            gateSize.x = lane * 0.92f;
            position.x = road.bounds.center.x;
        }
        else
        {
            return;
        }

        transform.position = position;
        transform.rotation = Quaternion.identity;

        LayoutGates();
    }

    private bool HasLanes()
    {
        return alignToPlayerLanes && laneX != null && laneX.Length >= 3;
    }

    private void MoveAhead()
    {
        if (!respawnAhead || player == null) return;

        Vector3 forward = transform.forward;

        float along = Vector3.Dot(
            player.position - transform.position,
            forward);

        transform.position += forward * (along + aheadDistance);
    }

    // Called by RandomQuestionManager when multiple choice is selected.
    public void ShowNextQuestion()
    {
        if (finished) return;

        if (GameManager.Instance != null &&
            GameManager.Instance.IsGameEnded)
            return;

        hasSubmittedCurrentQuestion = false;

        ClearBlockedLane();
        NextQuestion();

        // Move the gates in front of the player.
        MoveAhead();

        foreach (var gate in gates)
        {
            if (gate != null)
                gate.gameObject.SetActive(true);
        }
    }

    // Called by RandomQuestionManager when true / false is selected.
    // Shows the statement in the same panel, puts "True" and "False" on two
    // lanes and blocks the third lane with a cube the player cannot enter.
    public void ShowTrueFalseQuestion()
    {
        if (finished) return;

        if (GameManager.Instance != null &&
            GameManager.Instance.IsGameEnded)
            return;

        var entry = NextTrueFalseEntry();

        if (entry == null)
        {
            Debug.LogError("GateQuestionManager: No true / false questions available.");
            return;
        }

        hasSubmittedCurrentQuestion = false;

        int blockedLane = PickBlockedLane();

        // The two open lanes, left to right.
        var open = new List<int>();
        for (int i = 0; i < 3; i++)
            if (i != blockedLane) open.Add(i);

        // Randomly decide which open lane is "True".
        bool trueOnLeft = Random.Range(0, 2) == 0;
        int trueLane = trueOnLeft ? open[0] : open[1];
        int falseLane = trueOnLeft ? open[1] : open[0];

        Current = new GateQuestion
        {
            text = entry.statement,
            answers = new string[3],
            correctIndex = entry.isTrue ? trueLane : falseLane
        };
        Current.answers[trueLane] = KhmerTrueFalseBank.TrueLabel;
        Current.answers[falseLane] = KhmerTrueFalseBank.FalseLabel;
        Current.answers[blockedLane] = "";

        questionsAsked++;

        // The two open gates are lettered ក and ខ from left to right.
        var letters = new string[3];
        letters[open[0]] = MathAnswerGate.LetterFor(0);
        letters[open[1]] = MathAnswerGate.LetterFor(1);
        letters[blockedLane] = "";

        if (Hud != null) Hud.ShowQuestion(Current.Text, letters, Current.answers);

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

    // Always block an outside lane so both answers can still be reached.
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
            var body = blocker.AddComponent<Rigidbody>();
            body.isKinematic = true;
            blocker.AddComponent<LaneObstacle>();

            blocker.GetComponent<Renderer>().material.color = blockerColor;
        }

        float x = gates[lane] != null
            ? gates[lane].transform.localPosition.x
            : (lane - 1) * gateSpacing;

        blocker.transform.localPosition = new Vector3(x, blockerHeight * 0.5f, 0f);
        blocker.transform.localScale = new Vector3(gateSize.x, blockerHeight, gateSize.x * 0.6f);
        blocker.SetActive(true);
    }

    public void HitObstacle()
    {
        if (finished || hasSubmittedCurrentQuestion || GameManager.Instance.IsGameEnded)
            return;

        hasSubmittedCurrentQuestion = true;
        AudioManager.PlaySound("hit");
        GameManager.Instance.onObstacleHit();
        if (Hud != null) Hud.ShowFeedback(wrongMessage, false);

        ClearBlockedLane();
        foreach (var gate in gates)
            if (gate != null) gate.gameObject.SetActive(false);

        if (GameManager.Instance.IsGameEnded)
        {
            finished = true;
            if (Hud != null) Hud.HideQuestion();
        }
        else
        {
            RandomQuestionManager.Instance.QuestionFinished();
        }
    }
    private void ClearBlockedLane()
    {
        if (blocker != null)
            blocker.SetActive(false);

        if (playerController != null)
            playerController.BlockedLane = -1;
    }

    private KhmerTrueFalseBank.Entry NextTrueFalseEntry()
    {
        var all = KhmerTrueFalseBank.All;

        if (all == null || all.Length == 0)
            return null;

        // Shuffle the deck when all statements have been used.
        if (trueFalseDeck.Count == 0)
        {
            for (int i = 0; i < all.Length; i++)
                trueFalseDeck.Add(i);

            for (int i = trueFalseDeck.Count - 1; i > 0; i--)
            {
                int j = Random.Range(0, i + 1);
                (trueFalseDeck[i], trueFalseDeck[j]) = (trueFalseDeck[j], trueFalseDeck[i]);
            }
        }

        int pick = trueFalseDeck[trueFalseDeck.Count - 1];
        trueFalseDeck.RemoveAt(trueFalseDeck.Count - 1);

        return all[pick];
    }

    private void NextQuestion()
    {
        Current = NextBankQuestion();

        if (Current == null)
        {
            Debug.LogError("GateQuestionManager: No Khmer questions available.");
            return;
        }

        questionsAsked++;

        var letters = new string[3];
        for (int i = 0; i < 3; i++)
            letters[i] = MathAnswerGate.LetterFor(i);

        if (Hud != null) Hud.ShowQuestion(Current.Text, letters, Current.answers);

        for (int i = 0; i < 3; i++)
        {
            if (gates[i] != null)
                gates[i].SetAnswer(Current.answers[i], khmerFont, letters[i]);
        }
    }

    private GateQuestion NextBankQuestion()
    {
        if (KhmerQuestionBank.All == null ||
            KhmerQuestionBank.All.Length == 0)
        {
            return null;
        }

        // Shuffle the deck when all questions have been used.
        if (deck.Count == 0)
        {
            for (int i = 0; i < KhmerQuestionBank.All.Length; i++)
                deck.Add(i);

            for (int i = deck.Count - 1; i > 0; i--)
            {
                int j = Random.Range(0, i + 1);

                int temp = deck[i];
                deck[i] = deck[j];
                deck[j] = temp;
            }
        }

        int pick = deck[deck.Count - 1];
        deck.RemoveAt(deck.Count - 1);

        return KhmerQuestionBank.Make(pick);
    }

    // Called when the player enters one of the three answer gates.
    public void SubmitAnswer(MathAnswerGate gate)
    {
        if (finished ||
            hasSubmittedCurrentQuestion ||
            Current == null ||
            gate == null)
            return;

        if (GameManager.Instance != null &&
            GameManager.Instance.IsGameEnded)
            return;

        // Prevent multiple trigger events from submitting the same answer.
        hasSubmittedCurrentQuestion = true;

        bool correct = Current.IsCorrect(gate.index);
        AudioManager.PlaySound(correct ? "correct" : "wrong");

        // Green for the right answer, red for a wrong one.
        gate.ShowResult(correct);
        if (!correct && showRightGateWhenWrong)
        {
            int right = Current.correctIndex;
            if (right >= 0 && right < gates.Length && gates[right] != null &&
                gates[right].gameObject.activeSelf)
                gates[right].ShowResult(true);
        }

        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnAnswer(correct);
        }
        else if (correct)
        {
            score++;
        }

        if (Hud != null) Hud.ShowFeedback(correct ? correctMessage : wrongMessage, correct);

        ClearBlockedLane();

        if (GameManager.Instance != null &&
            GameManager.Instance.IsGameEnded)
        {
            finished = true;

            StartCoroutine(HideGatesAfter(resultShowSeconds, questionsAsked));

            if (Hud != null) Hud.HideQuestion();

            return;
        }

        // Keep the coloured gates visible for a moment, then hide them
        // while the next question is selected.
        StartCoroutine(HideGatesAfter(resultShowSeconds, questionsAsked));

        if (RandomQuestionManager.Instance != null)
        {
            RandomQuestionManager.Instance.QuestionFinished();
        }
        else
        {
            Debug.LogWarning(
                "RandomQuestionManager is missing from the scene.",
                this);
        }
    }

    // Hides the gates after the green / red colour has been shown.
    // Skipped if a new question has already started.
    private IEnumerator HideGatesAfter(float seconds, int questionNumber)
    {
        yield return new WaitForSeconds(seconds);

        if (questionNumber != questionsAsked) yield break;

        foreach (var g in gates)
        {
            if (g != null)
                g.gameObject.SetActive(false);
        }
    }
}
