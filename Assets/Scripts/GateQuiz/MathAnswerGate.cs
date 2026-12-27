using TMPro;
using UnityEngine;

public class MathAnswerGate : MonoBehaviour
{

    public static readonly string[] Letters = { "ក", "ខ", "គ" };

    public static string LetterFor(int i)
    {
        return i >= 0 && i < Letters.Length ? Letters[i] : "";
    }

    [Tooltip("Position of this gate: 0, 1 or 2. Matches the answer shown here.")]
    public int index;
    public Color gateColor = new Color(0.2f, 0.55f, 0.9f, 1f);
    public Color textColor = Color.white;
    [Tooltip("Gate colour after the player runs through the right answer.")]
    public Color correctColor = new Color(0.2f, 0.75f, 0.3f, 1f);
    [Tooltip("Gate colour after the player runs through a wrong answer.")]
    public Color wrongColor = new Color(0.9f, 0.2f, 0.2f, 1f);
    [Tooltip("Multiplier for the answer text size.")]
    public float textScale = 1f;

    public TMP_Text[] labels;     // [0] = front, [1] = back
    public string Value { get; private set; }

    Renderer panelRenderer;

    void Awake()
    {
        EnsureLabels();
        if (panelRenderer == null)
        {
            var panel = transform.Find("Panel");
            if (panel != null) panelRenderer = panel.GetComponent<Renderer>();
        }
        if (panelRenderer != null && Application.isPlaying)
            panelRenderer.material.color = gateColor;
    }

    // Builds (or resizes) the visible gate: a panel, a trigger collider and the two answer labels.
    // Safe to call more than once.
    public void Build(Vector3 size)
    {
        var panelTf = transform.Find("Panel");
        GameObject panel;
        if (panelTf == null)
        {
            panel = GameObject.CreatePrimitive(PrimitiveType.Cube);
            panel.name = "Panel";
            panel.transform.SetParent(transform, false);
            Remove(panel.GetComponent<Collider>());
        }
        else
        {
            panel = panelTf.gameObject;
        }
        panel.transform.localPosition = new Vector3(0f, size.y * 0.5f, 0f);
        panel.transform.localScale = size;
        panelRenderer = panel.GetComponent<Renderer>();

        var box = GetComponent<BoxCollider>();
        if (box == null) box = gameObject.AddComponent<BoxCollider>();
        box.isTrigger = true;
        box.center = new Vector3(0f, size.y * 0.5f, 0f);
        box.size = new Vector3(size.x, size.y, Mathf.Max(size.z, 1.5f));

        // A kinematic Rigidbody makes sure trigger events fire for any moving player.
        var rb = GetComponent<Rigidbody>();
        if (rb == null) rb = gameObject.AddComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;

        EnsureLabels();
        float depth = size.z * 0.5f + 0.02f;
        labels[0].transform.localPosition = new Vector3(0f, size.y * 0.5f, -depth);
        labels[1].transform.localPosition = new Vector3(0f, size.y * 0.5f, depth);
        var area = new Vector2(size.x * 0.9f, size.y * 0.85f);
        labels[0].rectTransform.sizeDelta = area;
        labels[1].rectTransform.sizeDelta = area;

        if (Application.isPlaying && panelRenderer != null) panelRenderer.material.color = gateColor;
    }

    // Creates the front and back labels if they are missing.
    void EnsureLabels()
    {
        if (labels != null && labels.Length == 2 && labels[0] != null && labels[1] != null) return;

        float height = 1.75f;
        float depth = 0.25f;
        var area = new Vector2(2.7f, 3f);
        var panel = transform.Find("Panel");
        if (panel != null)
        {
            height = panel.localPosition.y;
            depth = panel.localScale.z * 0.5f + 0.02f;
            area = new Vector2(panel.localScale.x * 0.9f, panel.localScale.y * 0.85f);
        }

        labels = new TMP_Text[2];
        labels[0] = MakeLabel("Label_Front", new Vector3(0f, height, -depth), Quaternion.identity, area);
        labels[1] = MakeLabel("Label_Back", new Vector3(0f, height, depth), Quaternion.Euler(0f, 180f, 0f), area);
    }

    TMP_Text MakeLabel(string labelName, Vector3 localPos, Quaternion localRot, Vector2 area)
    {
        var go = new GameObject(labelName);
        var tmp = go.AddComponent<TextMeshPro>();
        go.transform.SetParent(transform, false);
        go.transform.localPosition = localPos;
        go.transform.localRotation = localRot;

        tmp.rectTransform.sizeDelta = area;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.enableAutoSizing = true;
        tmp.fontSizeMin = 1f;
        tmp.fontSizeMax = 10f * textScale;
        tmp.color = textColor;
        tmp.text = "?";
        return tmp;
    }

    // The GateQuestionManager calls this to give the gate its answer (and the Khmer font).
    // The gate shows only "letter" (e.g. "ក"); the answer text is kept in Value.
    public void SetAnswer(string answer, TMP_FontAsset font, string letter)
    {
        EnsureLabels();
        if (font != null)
            for (int i = 0; i < labels.Length; i++)
                if (labels[i] != null) labels[i].font = font;

        Value = answer;
        SetText(letter);
        ResetColor();
    }

    // Turns the gate green (right answer) or red (wrong answer).
    public void ShowResult(bool correct)
    {
        SetPanelColor(correct ? correctColor : wrongColor);
    }

    // Back to the normal gate colour for the next question.
    public void ResetColor()
    {
        SetPanelColor(gateColor);
    }

    void SetPanelColor(Color color)
    {
        if (!Application.isPlaying) return;
        if (panelRenderer == null)
        {
            var panel = transform.Find("Panel");
            if (panel != null) panelRenderer = panel.GetComponent<Renderer>();
        }
        if (panelRenderer != null) panelRenderer.material.color = color;
    }

    void SetText(string text)
    {
        EnsureLabels();
        for (int i = 0; i < labels.Length; i++)
            if (labels[i] != null) labels[i].text = text;
    }

    void OnTriggerEnter(Collider other)
    {
        if (!IsPlayer(other)) return;
        if (GateQuestionManager.Instance != null) GateQuestionManager.Instance.SubmitAnswer(this);
    }

    // Player = tagged "Player", or has a CharacterController / Rigidbody on it or a parent.
    static bool IsPlayer(Collider other)
    {
        if (other.CompareTag("Player")) return true;
        if (other.GetComponentInParent<CharacterController>() != null) return true;
        return other.attachedRigidbody != null && other.attachedRigidbody.CompareTag("Player");
    }

    static void Remove(Object obj)
    {
        if (obj == null) return;
        if (Application.isPlaying) Destroy(obj);
        else DestroyImmediate(obj);
    }
}
