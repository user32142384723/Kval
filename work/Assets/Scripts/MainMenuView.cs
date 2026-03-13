using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [Header("Кнопки меню")]
    public Button startButton;       // кнопка "Начать тест"
    public Button highScoreButton;   // кнопка "Таблица рекордов"
    public Button quitButton;        // кнопка "Выход"

    void Start()
    {
        // Очистка и подключение слушателей через Inspector
        if (startButton != null)
        {
            startButton.onClick.RemoveAllListeners();
            startButton.onClick.AddListener(() => LoadScene("QuizScene"));
        }

        if (highScoreButton != null)
        {
            highScoreButton.onClick.RemoveAllListeners();
            highScoreButton.onClick.AddListener(() => LoadScene("ResultScene"));
        }

        if (quitButton != null)
        {
            quitButton.onClick.RemoveAllListeners();
            quitButton.onClick.AddListener(QuitGame);
        }
    }

    private void LoadScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    private void QuitGame()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false; // чтобы в редакторе остановить игру
#endif
    }
}