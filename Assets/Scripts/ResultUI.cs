using TMPro;
using UnityEngine;

public class ResultUI : MonoBehaviour
{
    public TMP_Text finalScoreText;
    public TMP_Text correctText;
    public int pointsPerAnswer = 20;

    private void Start()
    {
        finalScoreText.text = "Final Score: " + GameManager.LastCorrect * pointsPerAnswer;
        correctText.text = "Correct answers: " + GameManager.LastCorrect + " / " + GameManager.LastTarget;
    }
}