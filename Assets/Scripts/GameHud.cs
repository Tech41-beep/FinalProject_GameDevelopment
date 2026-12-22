using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// In-game HUD. The HUD is a Canvas in GameScene ("GameHUD") with these
// objects, which you can move, resize and restyle in the Scene view:
//   ScorePanel      - score
//   QuestionPanel   - question, answer list and correct / wrong message
//   QuestionRecord  - correct answers / target, with a progress bar
//   Hearts          - one heart per life
// This script only fills in the values. Khmer texts use KhmerText.
// Tools > Khmer Quiz > Set Up Game Scene creates the objects.
public class GameHud : MonoBehaviour
{
    public static GameHud Instance { get; private set; }

    [Header("Score Panel")]
    public KhmerText scoreValue;

    [Header("Question Panel")]
    public GameObject questionPanel;
    public KhmerText questionText;
    public KhmerText answersText;
    public KhmerText feedbackText;
    [Tooltip("Hide the question panel until the first question appears.")]
    public bool hideQuestionAtStart = true;
    public float feedbackSeconds = 1.5f;
    public Color correctColor = new Color(0.45f, 0.9f, 0.5f, 1f);
    public Color wrongColor = new Color(1f, 0.45f, 0.45f, 1f);

    [Header("Question Record")]
    public KhmerText recordValue;
    [Tooltip("Fill image of the progress bar (its right anchor is moved).")]
    public RectTransform progressFill;

    [Header("Hearts")]
    [Tooltip("Parent of the heart images. The first heart is copied if more are needed.")]
    public Transform heartsRow;
    public Color heartFull = new Color(0.95f, 0.25f, 0.33f, 1f);
    public Color heartEmpty = new Color(1f, 1f, 1f, 0.22f);

    private readonly List<Image> hearts = new List<Image>();
    private Coroutine feedbackRoutine;
    private int lastScore = -1;
    private int lastLives = -1;
    private static bool warnedMissing;

    // The HUD in the scene, or null (with a warning) if there is none.
    public static GameHud Create()
    {
        if (Instance != null) return Instance;

        var hud = FindFirstObjectByType<GameHud>();
        if (hud == null && !warnedMissing)
        {
            warnedMissing = true;
            Debug.LogWarning("GameHud: No GameHUD in the scene. Run Tools > Khmer Quiz > Set Up Game Scene.");
        }
        return hud;
    }

    private void Awake()
    {
        Instance = this;

        hearts.Clear();
        if (heartsRow != null)
            foreach (Transform child in heartsRow)
            {
                var img = child.GetComponent<Image>();
                if (img != null) hearts.Add(img);
            }

        if (feedbackText != null) feedbackText.gameObject.SetActive(false);
        if (hideQuestionAtStart && questionPanel != null) questionPanel.SetActive(false);
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    // ---------- called by GameManager ----------

    public void Refresh(int score, int target, int lives, int maxLives)
    {
        target = Mathf.Max(1, target);
        maxLives = Mathf.Max(1, maxLives);

        if (scoreValue != null) scoreValue.Text = GameManager.ToKhmer(score);

        if (recordValue != null)
            recordValue.Text = GameManager.ToKhmer(Mathf.Min(score, target)) + " / " +
                               GameManager.ToKhmer(target);

        if (progressFill != null)
            progressFill.anchorMax = new Vector2(Mathf.Clamp01((float)score / target), progressFill.anchorMax.y);

        SetHeartCount(maxLives);
        for (int i = 0; i < hearts.Count; i++)
            hearts[i].color = i < lives ? heartFull : heartEmpty;

        if (lastScore >= 0 && score > lastScore && scoreValue != null)
            StartCoroutine(Punch(scoreValue.transform, 1.35f));

        if (lastLives >= 0 && lives < lastLives && lives < hearts.Count)
            StartCoroutine(Punch(hearts[lives].transform, 1.5f));

        lastScore = score;
        lastLives = lives;
    }

    // ---------- called by GateQuestionManager ----------

    // Shows a question and its answer list, e.g. "ក. ... ខ. ... គ. ...".
    // letters[i] is the letter on gate i; empty answers (a blocked lane) are skipped.
    public void ShowQuestion(string question, string[] letters, string[] answers)
    {
        if (questionPanel != null) questionPanel.SetActive(true);
        if (questionText != null) questionText.Text = question;

        var line = new System.Text.StringBuilder();
        if (answers != null)
        {
            for (int i = 0; i < answers.Length; i++)
            {
                if (string.IsNullOrEmpty(answers[i])) continue;
                if (line.Length > 0) line.Append("      ");
                string letter = letters != null && i < letters.Length ? letters[i] : "";
                if (letter.Length > 0) line.Append(letter).Append(". ");
                line.Append(answers[i]);
            }
        }

        if (answersText != null) answersText.Text = line.ToString();
    }

    public void HideQuestion()
    {
        if (questionPanel != null) questionPanel.SetActive(false);
    }

    public void ShowFeedback(string message, bool correct)
    {
        if (feedbackText == null) return;
        if (feedbackRoutine != null) StopCoroutine(feedbackRoutine);
        feedbackRoutine = StartCoroutine(Feedback(message, correct));
    }

    // ---------- helpers ----------

    private void SetHeartCount(int count)
    {
        if (heartsRow == null || hearts.Count == 0 || hearts.Count == count) return;

        while (hearts.Count > count)
        {
            Destroy(hearts[hearts.Count - 1].gameObject);
            hearts.RemoveAt(hearts.Count - 1);
        }

        while (hearts.Count < count)
        {
            var copy = Instantiate(hearts[0], heartsRow);
            copy.name = "Heart" + (hearts.Count + 1);
            hearts.Add(copy);
        }
    }

    private IEnumerator Feedback(string message, bool correct)
    {
        feedbackText.Text = message;
        feedbackText.Color = correct ? correctColor : wrongColor;
        feedbackText.gameObject.SetActive(true);

        yield return new WaitForSecondsRealtime(feedbackSeconds);

        feedbackText.gameObject.SetActive(false);
        feedbackRoutine = null;
    }

    private static IEnumerator Punch(Transform target, float peak)
    {
        const float duration = 0.3f;
        for (float t = 0f; t < duration; t += Time.unscaledDeltaTime)
        {
            target.localScale = Vector3.one * Mathf.Lerp(1f, peak, Mathf.Sin(t / duration * Mathf.PI));
            yield return null;
        }
        target.localScale = Vector3.one;
    }
}
