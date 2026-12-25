using System;
using System.Collections.Generic;
using System.Linq;
using WordMaster.Models.Questions;

namespace WordMaster.Models
{
    /// <summary>
    /// Quizde verilen tek bir cevap
    /// </summary>
    public class QuizAnswer
    {
        public int WordID { get; set; }
        public QuestionType QuestionType { get; set; }
        public string UserAnswer { get; set; }
        public bool IsCorrect { get; set; }
        public bool IsRetry { get; set; }
    }

    /// <summary>
    /// Bir quiz oturumunun sonucu. Puan ve doğru sayısı yalnızca ilk turdan hesaplanır.
    /// </summary>
    public class QuizResult
    {
        private readonly List<QuizAnswer> _answers = new List<QuizAnswer>();

        public QuizResult(int userId)
        {
            UserID = userId;
            StartedAt = DateTime.Now;
        }

        public int UserID { get; private set; }
        public DateTime StartedAt { get; private set; }

        public IReadOnlyList<QuizAnswer> Answers
        {
            get { return _answers; }
        }

        public void AddAnswer(Question question, string userAnswer, bool isCorrect, bool isRetry)
        {
            if (question == null) throw new ArgumentNullException("question");
            _answers.Add(new QuizAnswer
            {
                WordID = question.Word.WordID,
                QuestionType = question.Type,
                UserAnswer = userAnswer,
                IsCorrect = isCorrect,
                IsRetry = isRetry
            });
        }

        public int TotalQuestions
        {
            get { return _answers.Count(a => !a.IsRetry); }
        }

        public int CorrectCount
        {
            get { return _answers.Count(a => !a.IsRetry && a.IsCorrect); }
        }

        public int Score
        {
            get { return CorrectCount * Common.LevelCalculator.PointsPerCorrectAnswer; }
        }

        public bool IsPerfect
        {
            get { return TotalQuestions > 0 && CorrectCount == TotalQuestions; }
        }
    }

    /// <summary>
    /// Quiz kaydedildikten sonra kullanıcıya gösterilen özet
    /// </summary>
    public class QuizSummary
    {
        public int Score { get; set; }
        public int CorrectCount { get; set; }
        public int TotalQuestions { get; set; }
        public int TotalPoints { get; set; }
        public int OldLevel { get; set; }
        public int NewLevel { get; set; }
        public int Streak { get; set; }
        public List<string> NewBadges { get; set; } = new List<string>();

        public bool LeveledUp
        {
            get { return NewLevel > OldLevel; }
        }
    }
}
