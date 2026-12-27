using TMPro;
using UnityEngine;

public class ResultUI : MonoBehaviour
{
    public TMP_Text finalScoreText;
    public TMP_Text correctText;

    private void Start()
    {
        if (finalScoreText != null)
            finalScoreText.text = "Final Score: " + GameManager.LastCorrect * GameManager.PointsPerAnswer;

        if (correctText != null)
            correctText.text = "Correct answers: " + GameManager.LastCorrect + " / " + GameManager.LastTarget;
    }
}