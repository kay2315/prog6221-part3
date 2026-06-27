public class QuizManager
{
    private List<QuizQuestion> _questions;

    private int _currentIndex = 0;

    private int _score = 0;

    public QuizManager()
    {
        _questions = new List<QuizQuestion>
        {
            new QuizQuestion
            {
                Question =
                "What should you do if you receive an email asking for your password?",

                Options =
                new List<string>
                {
                    "A",
                    "B",
                    "C",
                    "D"
                },

                CorrectAnswer = "C",

                Explanation =
                "Reporting phishing emails helps prevent scams."
            },

            // Add 9+ more questions
        };
    }

    public QuizQuestion GetCurrentQuestion()
    {
        return _questions[_currentIndex];
    }

    public bool SubmitAnswer(string answer)
    {
        bool correct =
            answer ==
            _questions[_currentIndex]
            .CorrectAnswer;

        if (correct)
            _score++;

        _currentIndex++;

        return correct;
    }

    public bool IsFinished()
    {
        return _currentIndex >= _questions.Count;
    }

    public string GetFinalScore()
    {
        return $"{_score}/{_questions.Count}";
    }

    public string GetFinalMessage()
    {
        if (_score >= 8)
            return "Great Job!";

        return "Keep learning cybersecurity.";
    }

    public void ResetQuiz()
    {
        _currentIndex = 0;
        _score = 0;
    }
}
