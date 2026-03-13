using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class QuizView : MonoBehaviour
{
    [Header("UI Элементы")]
    public TMP_Text questionText;       // текст вопроса
    public TMP_Text progressText;       // индикатор прогресса
    public Button[] answerButtons;      // массив кнопок для ответов (подключается через Inspector)

    [Header("Логика викторины")]
    public QuizHandler quizHandler;     // объект QuizManager с вопросами

    void Start()
    {
        SetupButtons();   // подключаем кнопки
        DisplayQuestion(); // показываем первый вопрос
    }

    private void SetupButtons()
    {
        for (int i = 0; i < answerButtons.Length; i++)
        {
            int index = i; // локальная копия индекса для слушателя
            answerButtons[i].onClick.RemoveAllListeners();
            answerButtons[i].onClick.AddListener(() => OnAnswerClicked(index));
        }
    }

    private void DisplayQuestion()
    {
        Question q = quizHandler.GetCurrentQuestion();

        if (q != null)
        {
            // показываем вопрос и прогресс
            questionText.text = q.questionText;
            progressText.text = $"Вопрос {quizHandler.currentQuestionIndex + 1}/{quizHandler.questions.Count}";

            // показываем варианты ответа на кнопках
            for (int i = 0; i < answerButtons.Length; i++)
            {
                if (i < q.answers.Length)
                {
                    answerButtons[i].gameObject.SetActive(true);
                    answerButtons[i].GetComponentInChildren<TMP_Text>().text = q.answers[i];
                }
                else
                {
                    answerButtons[i].gameObject.SetActive(false);
                }
            }
        }
        else
        {
            // Если вопросы закончились ? сразу на экран результатов
            SceneManager.LoadScene("ResultScene");
        }
    }

    private void OnAnswerClicked(int index)
    {
        quizHandler.CheckAnswer(index);  // проверяем ответ и увеличиваем счетчик
        DisplayQuestion();               // показываем следующий вопрос или переходим на результат
    }
}