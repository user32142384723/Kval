using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Question
{
    public string questionText;
    public string[] answers;       // 4 варианта
    public int correctAnswerIndex; // индекс правильного ответа (0–3)
}

public class QuizHandler : MonoBehaviour
{
    [Header("Список вопросов")]
    public List<Question> questions;

    [HideInInspector] public int currentQuestionIndex = 0;
    [HideInInspector] public int correctAnswers = 0;

    void Awake()
    {
        // Чтобы объект сохранялся между сценами
        if (FindObjectsOfType<QuizHandler>().Length > 1)
        {
            Destroy(gameObject);
            return;
        }
        DontDestroyOnLoad(gameObject);
    }

    public Question GetCurrentQuestion()
    {
        if (currentQuestionIndex < questions.Count)
            return questions[currentQuestionIndex];
        else
            return null;
    }

    public void CheckAnswer(int selectedIndex)
    {
        Question q = GetCurrentQuestion();
        if (q == null) return;

        if (selectedIndex == q.correctAnswerIndex)
            correctAnswers++;

        currentQuestionIndex++;
    }

    public void RestartQuiz()
    {
        currentQuestionIndex = 0;
        correctAnswers = 0;
    }
}