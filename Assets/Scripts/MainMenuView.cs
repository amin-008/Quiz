using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuView : MonoBehaviour
{
    public void StartQuiz()
    {
        SceneManager.LoadScene("Quiz");
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}