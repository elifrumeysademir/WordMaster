using System;

namespace WordMaster.Models
{
    /// <summary>
    /// Ana sayfadaki "bugün" özeti
    /// </summary>
    public class TodaySummary
    {
        /// <summary>
        /// Bugün quizde cevaplanan farklı kelime sayısı (günlük hedefle karşılaştırılır)
        /// </summary>
        public int WordsToday { get; set; }
        public int PointsToday { get; set; }

        /// <summary>
        /// Tekrar zamanı gelmiş kelime sayısı
        /// </summary>
        public int DueReviews { get; set; }

        /// <summary>
        /// Sık yanlış yapılan, pratik gerektiren kelime sayısı
        /// </summary>
        public int WeakWords { get; set; }
    }

    /// <summary>
    /// Bir günde kazanılan puan
    /// </summary>
    public class DailyPoints
    {
        public DateTime Date { get; set; }
        public int Points { get; set; }

        /// <summary>
        /// Günün kısa Türkçe adı (Pzt, Sal...)
        /// </summary>
        public string DayName
        {
            get
            {
                string[] names = { "Paz", "Pzt", "Sal", "Çar", "Per", "Cum", "Cmt" };
                return names[(int)Date.DayOfWeek];
            }
        }
    }

    /// <summary>
    /// İstatistik ekranının genel sayıları
    /// </summary>
    public class OverallStats
    {
        public int TotalPoints { get; set; }
        public int LearnedWords { get; set; }
        public int SeenWords { get; set; }
        public int CorrectAnswers { get; set; }
        public int WrongAnswers { get; set; }
        public int QuizCount { get; set; }

        public int AccuracyPercent
        {
            get
            {
                int total = CorrectAnswers + WrongAnswers;
                return total == 0 ? 0 : (int)Math.Round(CorrectAnswers * 100.0 / total);
            }
        }
    }

    /// <summary>
    /// En çok zorlanılan kelime
    /// </summary>
    public class HardWord
    {
        public string EnglishWord { get; set; }
        public string TurkishMeaning { get; set; }
        public int WrongCount { get; set; }
        public int CorrectCount { get; set; }
    }
}
