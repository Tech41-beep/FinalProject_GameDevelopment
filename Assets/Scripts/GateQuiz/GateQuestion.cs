// One question with three text answers (one per gate) and the index of the correct one.
// Works for addition questions and for the Khmer question bank.
[System.Serializable]
public class GateQuestion
{
    public string text;
    public string[] answers = new string[3]; // answers[i] is shown on gate i
    public int correctIndex;                 // which gate is correct: 0, 1 or 2

    public string Text => text;
    public string CorrectAnswer => answers[correctIndex];

    public bool IsCorrect(int gateIndex)
    {
        return gateIndex == correctIndex;
    }
}
