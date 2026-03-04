using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class ResultView : MonoBehaviour
{
    public TMP_Text resultText;

    void Start()
    {
        int score = PlayerPrefs.GetInt("Score", 0);

        resultText.text = "Правильных ответов: " + score + " из 10";
    }

    public void Restart()
    {
        SceneManager.LoadScene("Quiz");
    }

    public void BackToMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}