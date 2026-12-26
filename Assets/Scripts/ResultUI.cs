using TMPro;
using UnityEngine;

public class ResultUI : MonoBehaviour
{
    public TMP_Text finalScoreText;
    public TMP_Text correctText;

    private void Start()
    {
        finalScoreText.text = "Final Score: " + GameManager.LastCorrect * GameManager.PointsPerAnswer;
        correctText.text = "Correct answers: " + GameManager.LastCorrect + " / " + GameManager.LastTarget;
    }
}