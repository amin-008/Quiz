using System;

[System.Serializable]
public class Question
{
    public string questionText;
    public string[] answers;
    public int correctAnswer;

    public Question(string questionText, string[] answers, int correctAnswer)
    {
        this.questionText = questionText;
        this.answers = answers;
        this.correctAnswer = correctAnswer;
    }

    public bool IsCorrect(int index)
    {
        return index == correctAnswer;
    }

    public void ShuffleAnswers()
    {
        for (int i = 0; i < answers.Length; i++)
        {
            int randomIndex = UnityEngine.Random.Range(i, answers.Length);

            string temp = answers[i];
            answers[i] = answers[randomIndex];
            answers[randomIndex] = temp;

            if (correctAnswer == i)
                correctAnswer = randomIndex;
            else if (correctAnswer == randomIndex)
                correctAnswer = i;
        }
    }
}