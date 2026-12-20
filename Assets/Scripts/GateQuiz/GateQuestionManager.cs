
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GateQuestionManager : MonoBehaviour
{
    public static GateQuestionManager Instance { get; private set; }

    [Header("Khmer Font")]
    [Tooltip("Drag your Battambang-Regular.ttf font here.")]
    public Font khmerSourceFont;

    [Tooltip("Optional TextMeshPro Khmer font asset.")]
    public TMP_FontAsset khmerFont;

    [Header("Gates (Exactly 3)")]
    public MathAnswerGate[] gates = new MathAnswerGate[3];
    public float gateSpacing = 3.33f;
    public Vector3 gateSize = new Vector3(3f, 3.5f, 0.4f);

    [Header("Runner")]
    public bool alignToPlayerLanes = true;
    public bool respawnAhead = true;
    public float aheadDistance = 25f;

    [Header("Messages")]
    public string correctMessage = "ត្រឹមត្រូវ!";
    public string wrongMessage = "ខុសហើយ!";
    public string scoreLabel = "ពិន្ទុ: ";

    [Header("Progress")]
    public int score;
    public int questionsAsked;

    public GateQuestion Current { get; private set; }

    private readonly List<int> deck = new List<int>();

    private Transform player;
    private Renderer road;

    private string feedback = "";
    private float feedbackUntil;

    private GameObject hudRoot;
    private TextMeshProUGUI questionText;
    private TextMeshProUGUI infoText;
    private string lastInfo;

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

        BuildHud();

        // Hide gates until RandomQuestionManager selects multiple choice.
        foreach (var gate in gates)
        {
            if (gate != null)
                gate.gameObject.SetActive(false);
        }
    }

    private void Update()
    {
        if (infoText == null) return;

        string info = "";

        if (GameManager.Instance == null)
            info = scoreLabel + score;

        if (Time.time < feedbackUntil)
            info += (info.Length > 0 ? "    " : "") + feedback;

        if (info == lastInfo) return;

        lastInfo = info;
        infoText.text = info;
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;

        if (hudRoot != null)
            Destroy(hudRoot);
    }

    private void FindPlayer()
    {
        var pc = FindFirstObjectByType<PlayerController>();

        if (pc != null)
        {
            player = pc.transform;
            road = pc.road;
            return;
        }

        var go = GameObject.FindGameObjectWithTag("Player");

        if (go != null)
            player = go.transform;
    }

    private void ResolveFont()
    {
        if (khmerFont == null && khmerSourceFont != null)
            khmerFont = TMP_FontAsset.CreateFontAsset(khmerSourceFont);

        if (khmerFont == null &&
            GameManager.Instance != null &&
            GameManager.Instance.scoreText != null)
        {
            khmerFont = GameManager.Instance.scoreText.font;
        }

        if (khmerFont == null)
        {
            Debug.LogWarning(
                "GateQuestionManager: No Khmer font assigned.",
                this);
        }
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

            gates[i].transform.localPosition =
                new Vector3((i - 1) * gateSpacing, 0f, 0f);

            gates[i].Build(gateSize);
        }
    }

    private void AlignToLanes()
    {
        if (!alignToPlayerLanes || road == null) return;

        float lane = road.bounds.size.x / 3f;

        gateSpacing = lane;
        gateSize.x = lane * 0.92f;

        Vector3 position = transform.position;
        position.x = road.bounds.center.x;

        transform.position = position;
        transform.rotation = Quaternion.identity;

        LayoutGates();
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

        NextQuestion();

        // Move the gates in front of the player.
        MoveAhead();

        foreach (var gate in gates)
        {
            if (gate != null)
                gate.gameObject.SetActive(true);
        }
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

        if (questionText != null)
            questionText.text = Current.Text;

        for (int i = 0; i < 3; i++)
        {
            if (gates[i] != null)
                gates[i].SetAnswer(Current.answers[i], khmerFont);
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

        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnAnswer(correct);
        }
        else if (correct)
        {
            score++;
        }

        feedback = correct ? correctMessage : wrongMessage;
        feedbackUntil = Time.time + 1.5f;

        if (GameManager.Instance != null &&
            GameManager.Instance.IsGameEnded)
        {
            finished = true;

            foreach (var g in gates)
            {
                if (g != null)
                    g.gameObject.SetActive(false);
            }

            if (hudRoot != null)
                hudRoot.SetActive(false);

            return;
        }

        // Hide multiple-choice gates while another question is selected.
        foreach (var g in gates)
        {
            if (g != null)
                g.gameObject.SetActive(false);
        }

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

    private void BuildHud()
    {
        hudRoot = new GameObject("GateQuizCanvas");

        var canvas = hudRoot.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 50;

        var scaler = hudRoot.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        var panel = new GameObject(
            "Panel",
            typeof(RectTransform),
            typeof(Image));

        panel.transform.SetParent(hudRoot.transform, false);

        var panelRect = (RectTransform)panel.transform;

        panelRect.anchorMin = new Vector2(0.5f, 1f);
        panelRect.anchorMax = new Vector2(0.5f, 1f);
        panelRect.pivot = new Vector2(0.5f, 1f);
        panelRect.anchoredPosition = new Vector2(0f, -120f);
        panelRect.sizeDelta = new Vector2(1300f, 200f);

        panel.GetComponent<Image>().color =
            new Color(0f, 0f, 0f, 0.6f);

        questionText = MakeHudText(
            "Question",
            panel.transform,
            new Vector2(0f, 0.3f),
            new Vector2(1f, 1f),
            64f,
            24f);

        infoText = MakeHudText(
            "Info",
            panel.transform,
            new Vector2(0f, 0f),
            new Vector2(1f, 0.3f),
            40f,
            16f);
    }

    private TextMeshProUGUI MakeHudText(
        string objName,
        Transform parent,
        Vector2 anchorMin,
        Vector2 anchorMax,
        float maxSize,
        float minSize)
    {
        var go = new GameObject(objName, typeof(RectTransform));

        go.transform.SetParent(parent, false);

        var rect = (RectTransform)go.transform;

        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.offsetMin = new Vector2(20f, 8f);
        rect.offsetMax = new Vector2(-20f, -8f);

        var tmp = go.AddComponent<TextMeshProUGUI>();

        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = Color.white;
        tmp.enableAutoSizing = true;
        tmp.fontSizeMax = maxSize;
        tmp.fontSizeMin = minSize;
        tmp.raycastTarget = false;

        if (khmerFont != null)
            tmp.font = khmerFont;

        tmp.text = "";

        return tmp;
    }
}
