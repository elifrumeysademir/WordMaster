using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using WordMaster.Common;
using WordMaster.Interface;
using WordMaster.Models;

namespace WordMaster.Service
{
    /// <summary>
    /// Quiz oturumları ve kelime ilerlemesinden özet istatistikler üretir
    /// </summary>
    public class StatsService : IStatsService
    {
        /// <summary>
        /// "Zayıf kelime" tanımı: en az bir kez yanlış yapılmış ve son cevabı yanlış ya da yanlışı doğrusundan fazla
        /// (WordService.GetWeakWords ile aynı koşul)
        /// </summary>
        public const string WeakWordCondition = "up.WrongCount > 0 AND (up.LastQuality < 3 OR up.WrongCount >= up.CorrectCount)";

        public TodaySummary GetToday(int userId)
        {
            string sql = @"
                DECLARE @Today DATE = CAST(GETDATE() AS DATE);
                SELECT
                    (SELECT COUNT(DISTINCT a.WordID) FROM dbo.QuizAnswers a
                       JOIN dbo.QuizSessions s ON s.SessionID = a.SessionID
                      WHERE s.UserID = @UserID AND a.IsRetry = 0 AND a.AnsweredAt >= @Today),
                    (SELECT ISNULL(SUM(Score), 0) FROM dbo.QuizSessions WHERE UserID = @UserID AND CompletedAt >= @Today),
                    (SELECT COUNT(*) FROM dbo.UserProgress up WHERE up.UserID = @UserID AND up.NextReviewDate <= @Today),
                    (SELECT COUNT(*) FROM dbo.UserProgress up WHERE up.UserID = @UserID AND " + WeakWordCondition + ")";

            using (SqlConnection conn = SConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@UserID", userId);
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    reader.Read();
                    return new TodaySummary
                    {
                        WordsToday = reader.GetInt32(0),
                        PointsToday = reader.GetInt32(1),
                        DueReviews = reader.GetInt32(2),
                        WeakWords = reader.GetInt32(3)
                    };
                }
            }
        }

        public List<DailyPoints> GetLastSevenDays(int userId)
        {
            const string sql = @"
                SELECT CAST(CompletedAt AS DATE), SUM(Score)
                FROM dbo.QuizSessions
                WHERE UserID = @UserID AND CompletedAt >= DATEADD(DAY, -6, CAST(GETDATE() AS DATE))
                GROUP BY CAST(CompletedAt AS DATE)";

            Dictionary<DateTime, int> points = new Dictionary<DateTime, int>();
            using (SqlConnection conn = SConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@UserID", userId);
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read()) points[reader.GetDateTime(0).Date] = reader.GetInt32(1);
                }
            }

            List<DailyPoints> days = new List<DailyPoints>();
            for (int i = 6; i >= 0; i--)
            {
                DateTime day = DateTime.Today.AddDays(-i);
                int value;
                points.TryGetValue(day, out value);
                days.Add(new DailyPoints { Date = day, Points = value });
            }
            return days;
        }

        public OverallStats GetOverall(int userId)
        {
            const string sql = @"
                SELECT
                    ISNULL((SELECT TotalPoints FROM dbo.DailyGoals WHERE UserID = @UserID), 0),
                    (SELECT COUNT(*) FROM dbo.UserProgress WHERE UserID = @UserID AND RepetitionCount >= 1),
                    (SELECT COUNT(*) FROM dbo.UserProgress WHERE UserID = @UserID),
                    (SELECT ISNULL(SUM(CorrectCount), 0) FROM dbo.UserProgress WHERE UserID = @UserID),
                    (SELECT ISNULL(SUM(WrongCount), 0) FROM dbo.UserProgress WHERE UserID = @UserID),
                    (SELECT COUNT(*) FROM dbo.QuizSessions WHERE UserID = @UserID)";

            using (SqlConnection conn = SConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@UserID", userId);
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    reader.Read();
                    return new OverallStats
                    {
                        TotalPoints = reader.GetInt32(0),
                        LearnedWords = reader.GetInt32(1),
                        SeenWords = reader.GetInt32(2),
                        CorrectAnswers = reader.GetInt32(3),
                        WrongAnswers = reader.GetInt32(4),
                        QuizCount = reader.GetInt32(5)
                    };
                }
            }
        }

        public List<HardWord> GetHardestWords(int userId, int count)
        {
            const string sql = @"
                SELECT TOP (@Count) w.EnglishWord, w.TurkishMeaning, up.WrongCount, up.CorrectCount
                FROM dbo.UserProgress up
                JOIN dbo.Words w ON w.WordID = up.WordID
                WHERE up.UserID = @UserID AND up.WrongCount > 0
                ORDER BY up.WrongCount - up.CorrectCount DESC, up.WrongCount DESC, w.EnglishWord";

            List<HardWord> words = new List<HardWord>();
            using (SqlConnection conn = SConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@UserID", userId);
                cmd.Parameters.AddWithValue("@Count", count);
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        words.Add(new HardWord
                        {
                            EnglishWord = reader.GetString(0),
                            TurkishMeaning = reader.GetString(1),
                            WrongCount = reader.GetInt32(2),
                            CorrectCount = reader.GetInt32(3)
                        });
                    }
                }
            }
            return words;
        }
    }
}
