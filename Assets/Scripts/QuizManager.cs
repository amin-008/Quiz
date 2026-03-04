using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class QuizManager : MonoBehaviour
{
    public TMP_Text questionText;
    public TMP_Text progressText;

    public Button[] answerButtons;

    private Question[] questions;

    private int currentQuestion = 0;
    private int score = 0;

    void Start()
    {
        LoadQuestions();
        ShuffleQuestions();
        ShowQuestion();
    }

    void LoadQuestions()
    {
        questions = new Question[]
        {
            new Question(
                "Какой океан самый большой?",
                new string[]{"Атлантический","Индийский","Тихий","Северный Ледовитый"},
                2
            ),

            new Question(
                "Самая большая страна?",
                new string[]{"США","Китай","Россия","Канада"},
                2
            ),

            new Question(
                "Самый холодный материк?",
                new string[]{"Европа","Антарктида","Азия","Австралия"},
                1
            ),

            new Question(
                "Столица Франции?",
                new string[]{"Лион","Марсель","Париж","Ницца"},
                2
            ),

            new Question(
                "Самая высокая гора?",
                new string[]{"Эльбрус","Эверест","Монблан","Килиманджаро"},
                1
            ),

            new Question(
                "Где находится Сахара?",
                new string[]{"Азия","Америка","Африка","Австралия"},
                2
            ),

            new Question(
                "Самая длинная река?",
                new string[]{"Амазонка","Нил","Янцзы","Миссисипи"},
                1
            ),

            new Question(
                "Самый глубокий океан?",
                new string[]{"Атлантический","Индийский","Тихий","Южный"},
                2
            ),

            new Question(
                "Где находится Эверест?",
                new string[]{"Китай","Непал","Индия","Пакистан"},
                1
            ),

            new Question(
                "Самое глубокое озеро?",
                new string[]{"Байкал","Онтарио","Виктория","Каспийское"},
                0
            )
        };
    }
    void ShuffleQuestions()
    {
        for (int i = 0; i < questions.Length; i++)
        {
            Question temp = questions[i];
            int randomIndex = Random.Range(i, questions.Length);
            questions[i] = questions[randomIndex];
            questions[randomIndex] = temp;
        }
    }
    void ShowQuestion()
    {
        Question q = questions[currentQuestion];
        q.ShuffleAnswers();

        questionText.text = q.questionText;

        progressText.text = "Вопрос " + (currentQuestion + 1) + " / " + questions.Length;

        for (int i = 0; i < answerButtons.Length; i++)
        {
            answerButtons[i].GetComponentInChildren<TMP_Text>().text = q.answers[i];

            int index = i;

            answerButtons[i].onClick.RemoveAllListeners();

            answerButtons[i].onClick.AddListener(() => Answer(index));
        }
    }

    void Answer(int index)
    {
        if (questions[currentQuestion].IsCorrect(index))
        {
            score++;
        }

        currentQuestion++;

        if (currentQuestion < questions.Length)
        {
            ShowQuestion();
        }
        else
        {
            FinishQuiz();
        }
    }

    void FinishQuiz()
    {
        PlayerPrefs.SetInt("Score", score);

        SceneManager.LoadScene("Results");
    }
}