using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Shows a question at the top of the screen and three answer gates on the road.
// The player runs forward, picks a lane (left, middle, right) and runs through a gate.
// Result goes to GameManager.OnAnswer(correct), so score, lives, win and game over work as before.
// After each answer the gates jump ahead of the player with the next question.
//
// Question mode ON  (useKhmerQuestions): the 15 Khmer questions in KhmerQuestionBank.
// Question mode OFF: random addition, with Khmer digits.
//
// Setup: Unity menu  Tools > Gate Questions > Create Gate Question Manager With 3 Gates
public class GateQuestionManager : MonoBehaviour
{
    public static GateQuestionManager Instance { get; private set; }

    [Header("Questions")]
    [Tooltip("ON = 15 Khmer questions. OFF = random addition questions.")]
    public bool useKhmerQuestions = true;
    [Tooltip("Show numbers with Khmer digits in addition questions.")]
    public bool useKhmerDigits = true;

    [Header("Khmer font")]
    [Tooltip("Drag Assets/Fonts/Battambang-Regular.ttf here. A dynamic TextMesh Pro font is made from it at start.")]
    public Font khmerSourceFont;
    [Tooltip("Optional. A TextMesh Pro font asset. Used first when set.")]
    public TMP_FontAsset khmerFont;

    [Header("Addition range (used when Khmer questions are OFF)")]
    public int minNumber = 1;
    public int maxNumber = 9;

    [Header("Gates (exactly 3)")]
    public MathAnswerGate[] gates = new MathAnswerGate[3];
    public float gateSpacing = 3.33f;
    public Vector3 gateSize = new Vector3(3f, 3.5f, 0.4f);

    [Header("Runner")]
    [Tooltip("Match gates to the 3 lanes of the road used by PlayerController.")]
    public bool alignToPlayerLanes = true;
    [Tooltip("After each answer, move the gates ahead of the player.")]
    public bool respawnAhead = true;
    public float aheadDistance = 25f;

    [Header("Messages")]
    public string correctMessage = "ត្រឹមត្រូវ!";
    public string wrongMessage = "ខុសហើយ!";
    public string scoreLabel = "ពិន្ទុ: ";

    [Header("Progress (used only when there is no GameManager)")]
    public int score;
    public int questionsAsked;

    public GateQuestion Current { get; private set; }

    readonly List<int> deck = new List<int>();
    Transform player;
    Renderer road;
    string feedback = "";
    float feedbackUntil;
    GameObject hudRoot;
    TextMeshProUGUI questionText;
    TextMeshProUGUI infoText;
    string lastInfo;
    bool finished;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        FindPlayer();
        ResolveFont();
        CreateGates();
        AlignToLanes();
        BuildHud();
        NextQuestion();
        EnsureAhead();
    }

    void Update()
    {
        if (infoText == null) return;
        string info = "";
        if (GameManager.Instance == null) info = scoreLabel + score;
        if (Time.time < feedbackUntil) info += (info.Length > 0 ? "    " : "") + feedback;
        if (info == lastInfo) return;
        lastInfo = info;
        infoText.text = info;
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
        if (hudRoot != null) Destroy(hudRoot);
    }

    void FindPlayer()
    {
        var pc = FindFirstObjectByType<PlayerController>();
        if (pc != null)
        {
            player = pc.transform;
            road = pc.road;
            return;
        }
        var go = GameObject.FindGameObjectWithTag("Player");
        if (go != null) player = go.transform;
    }

    // Font priority: khmerFont, then a font made from khmerSourceFont, then the font of the score text.
    void ResolveFont()
    {
        if (khmerFont == null && khmerSourceFont != null)
            khmerFont = TMP_FontAsset.CreateFontAsset(khmerSourceFont);

        if (khmerFont == null && GameManager.Instance != null && GameManager.Instance.scoreText != null)
            khmerFont = GameManager.Instance.scoreText.font;

        if (khmerFont == null)
            Debug.LogWarning("GateQuestionManager: no Khmer font. Drag Battambang-Regular.ttf into Khmer Source Font.", this);
    }

    // Builds any gate that is missing, then places the three gates side by side.
    [ContextMenu("Create Gates")]
    public void CreateGates()
    {
        if (gates == null || gates.Length != 3) gates = new MathAnswerGate[3];

        for (int i = 0; i < 3; i++)
        {
            if (gates[i] != null) continue;

            var go = new GameObject("MathAnswerGate_" + (i + 1));
            go.transform.SetParent(transform, false);
            go.transform.localRotation = Quaternion.identity;

            var gate = go.AddComponent<MathAnswerGate>();
            gate.index = i;
            gates[i] = gate;
        }
        LayoutGates();
    }

    void LayoutGates()
    {
        for (int i = 0; i < 3; i++)
        {
            if (gates[i] == null) continue;
            gates[i].index = i;
            gates[i].transform.localPosition = new Vector3((i - 1) * gateSpacing, 0f, 0f);
            gates[i].Build(gateSize);
        }
    }

    // Same 3 lanes as PlayerController: road width divided by 3, centered on the road.
    void AlignToLanes()
    {
        if (!alignToPlayerLanes || road == null) return;

        float lane = road.bounds.size.x / 3f;
        gateSpacing = lane;
        gateSize.x = lane * 0.92f;

        Vector3 p = transform.position;
        p.x = road.bounds.center.x;
        transform.position = p;
        transform.rotation = Quaternion.identity; // the player runs along +Z
        LayoutGates();
    }

    // At start, make sure the gates are in front of the player.
    void EnsureAhead()
    {
        if (!respawnAhead || player == null) return;
        float along = Vector3.Dot(transform.position - player.position, transform.forward);
        if (along < 8f) MoveAhead();
    }

    // Moves the gate set so it is aheadDistance in front of the player.
    void MoveAhead()
    {
        if (!respawnAhead || player == null) return;
        Vector3 fwd = transform.forward;
        float along = Vector3.Dot(player.position - transform.position, fwd);
        transform.position += fwd * (along + aheadDistance);
    }

    // Makes the next question and shows its answers on the gates.
    [ContextMenu("Next Question")]
    public void NextQuestion()
    {
        Current = useKhmerQuestions ? NextBankQuestion() : GenerateAddition();
        questionsAsked++;

        if (questionText != null) questionText.text = Current.Text;
        for (int i = 0; i < 3; i++)
            if (gates[i] != null) gates[i].SetAnswer(Current.answers[i], khmerFont);
    }

    // Khmer questions: shuffled deck, each question once, then reshuffle.
    GateQuestion NextBankQuestion()
    {
        if (deck.Count == 0)
        {
            for (int i = 0; i < KhmerQuestionBank.All.Length; i++) deck.Add(i);
            for (int i = deck.Count - 1; i > 0; i--)
            {
                int j = Random.Range(0, i + 1);
                int tmp = deck[i];
                deck[i] = deck[j];
                deck[j] = tmp;
            }
        }
        int pick = deck[deck.Count - 1];
        deck.RemoveAt(deck.Count - 1);
        return KhmerQuestionBank.Make(pick);
    }

    string Num(int n)
    {
        return useKhmerDigits ? GameManager.ToKhmer(n) : n.ToString();
    }

    // Random addition question with three different answers. One is correct.
    public GateQuestion GenerateAddition()
    {
        int lo = Mathf.Max(0, Mathf.Min(minNumber, maxNumber));
        int hi = Mathf.Max(0, Mathf.Max(minNumber, maxNumber));

        int a = Random.Range(lo, hi + 1);
        int b = Random.Range(lo, hi + 1);
        int correct = a + b;

        // Wrong answers: close to the correct one, never equal to it, never negative,
        // never equal to each other. Offsets +1..+5 are always valid, so this cannot fail.
        int[] offsets = { -5, -4, -3, -2, -1, 1, 2, 3, 4, 5 };
        for (int i = offsets.Length - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            int tmp = offsets[i];
            offsets[i] = offsets[j];
            offsets[j] = tmp;
        }

        int[] wrong = new int[2];
        int count = 0;
        for (int i = 0; i < offsets.Length && count < 2; i++)
        {
            int value = correct + offsets[i];
            if (value < 0) continue;
            wrong[count++] = value;
        }

        var q = new GateQuestion();
        q.text = Num(a) + " + " + Num(b) + " = ?";
        q.correctIndex = Random.Range(0, 3);
        int w = 0;
        for (int i = 0; i < 3; i++)
            q.answers[i] = Num(i == q.correctIndex ? correct : wrong[w++]);
        return q;
    }

    // Called by a gate when the player runs into it.
    public void SubmitAnswer(MathAnswerGate gate)
    {
        if (finished || Current == null || gate == null) return;

        bool correct = Current.IsCorrect(gate.index);

        if (GameManager.Instance != null)
        {
            if (GameManager.Instance.IsGameEnded) return;
            GameManager.Instance.OnAnswer(correct);
        }
        else if (correct)
        {
            score++;
        }

        feedback = correct ? correctMessage : wrongMessage;
        feedbackUntil = Time.time + 1.5f;

        if (GameManager.Instance != null && GameManager.Instance.IsGameEnded)
        {
            finished = true;
            foreach (var g in gates) if (g != null) g.gameObject.SetActive(false);
            if (hudRoot != null) hudRoot.SetActive(false);
            return;
        }

        NextQuestion();
        MoveAhead();
    }

    // Question panel at the top of the screen (runtime UI, TextMesh Pro so Khmer works with a Khmer font).
    void BuildHud()
    {
        hudRoot = new GameObject("GateQuizCanvas");
        var canvas = hudRoot.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 50;
        var scaler = hudRoot.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        var panel = new GameObject("Panel", typeof(RectTransform), typeof(Image));
        panel.transform.SetParent(hudRoot.transform, false);
        var panelRect = (RectTransform)panel.transform;
        panelRect.anchorMin = new Vector2(0.5f, 1f);
        panelRect.anchorMax = new Vector2(0.5f, 1f);
        panelRect.pivot = new Vector2(0.5f, 1f);
        panelRect.anchoredPosition = new Vector2(0f, -120f);
        panelRect.sizeDelta = new Vector2(1300f, 200f);
        panel.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.6f);

        questionText = MakeHudText("Question", panel.transform, new Vector2(0f, 0.3f), new Vector2(1f, 1f), 64f, 24f);
        infoText = MakeHudText("Info", panel.transform, new Vector2(0f, 0f), new Vector2(1f, 0.3f), 40f, 16f);
    }

    TextMeshProUGUI MakeHudText(string objName, Transform parent, Vector2 anchorMin, Vector2 anchorMax, float maxSize, float minSize)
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
        if (khmerFont != null) tmp.font = khmerFont;
        tmp.text = "";
        return tmp;
    }
}
