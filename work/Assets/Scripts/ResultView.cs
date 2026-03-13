using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class ResultView : MonoBehaviour
{
    [Header("UI Элементы")]
    public TMP_Text scoreText;
    public TMP_Text highScoreText;

    [Header("Навигационные кнопки")]
    public Button restartButton;      // "Попробовать снова"
    public Button backToMenuButton;   // "В меню"

    [Header("Логика викторины")]
    public QuizHandler quizHandler;   // префаб QuizManager

    void Start()
    {
        SetupButtons();
        ShowResults();
    }

    private void SetupButtons()
    {
        if (restartButton != null)
        {
            restartButton.onClick.RemoveAllListeners();
            restartButton.onClick.AddListener(RestartQuiz);
        }

        if (backToMenuButton != null)
        {
            backToMenuButton.onClick.RemoveAllListeners();
            backToMenuButton.onClick.AddListener(BackToMenu);
        }
    }

    private void ShowResults()
    {
        int score = quizHandler.correctAnswers;
        scoreText.text = $"Правильных ответов: {score}/{quizHandler.questions.Count}";

        int highScore = PlayerPrefs.GetInt("HighScore", 0);
        if (score > highScore)
        {
            highScore = score;
            PlayerPrefs.SetInt("HighScore", highScore);
        }
        highScoreText.text = $"Лучший результат: {highScore}";
    }

    private void RestartQuiz()
    {
        quizHandler.RestartQuiz();
        SceneManager.LoadScene("QuizScene");
    }

    private void BackToMenu()
    {
        SceneManager.LoadScene("MainMenuScene");
    }
}