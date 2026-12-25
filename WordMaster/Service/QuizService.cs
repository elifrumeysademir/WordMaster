using System;
using System.Data;
using System.Data.SqlClient;
using WordMaster.Common;
using WordMaster.Interface;
using WordMaster.Models;

namespace WordMaster.Service
{
    /// <summary>
    /// Quiz sonunu tek işlemde (transaction) kaydeder:
    /// oturum ve cevaplar, puan/seviye, seri ve yeni rozetler.
    /// </summary>
    public class QuizService : IQuizService
    {
        public QuizSummary CompleteQuiz(QuizResult result)
        {
            if (result == null) throw new ArgumentNullException("result");

            QuizSummary summary = new QuizSummary
            {
                Score = result.Score,
                CorrectCount = result.CorrectCount,
                TotalQuestions = result.TotalQuestions
            };

            using (SqlConnection conn = SConnection.GetConnection())
            {
                conn.Open();
                using (SqlTransaction tx = conn.BeginTransaction())
                {
                    try
                    {
                        int sessionId = InsertSession(conn, tx, result);
                        InsertAnswers(conn, tx, sessionId, result);
                        UpdateGoals(conn, tx, result, summary);
                        AwardBadges(conn, tx, result, summary);
                        tx.Commit();
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }

            SCurrentUser.TotalPoints = summary.TotalPoints;
            SCurrentUser.UserLevel = summary.NewLevel;
            SCurrentUser.CurrentStreak = summary.Streak;
            SCurrentUser.StudiedToday = true;
            return summary;
        }

        private static int InsertSession(SqlConnection conn, SqlTransaction tx, QuizResult result)
        {
            const string sql = @"
                INSERT INTO dbo.QuizSessions (UserID, StartedAt, CompletedAt, TotalQuestions, CorrectCount, Score)
                VALUES (@UserID, @StartedAt, GETDATE(), @Total, @Correct, @Score);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using (SqlCommand cmd = new SqlCommand(sql, conn, tx))
            {
                cmd.Parameters.AddWithValue("@UserID", result.UserID);
                cmd.Parameters.AddWithValue("@StartedAt", result.StartedAt);
                cmd.Parameters.AddWithValue("@Total", result.TotalQuestions);
                cmd.Parameters.AddWithValue("@Correct", result.CorrectCount);
                cmd.Parameters.AddWithValue("@Score", result.Score);
                return (int)cmd.ExecuteScalar();
            }
        }

        private static void InsertAnswers(SqlConnection conn, SqlTransaction tx, int sessionId, QuizResult result)
        {
            const string sql = @"
                INSERT INTO dbo.QuizAnswers (SessionID, WordID, QuestionType, UserAnswer, IsCorrect, IsRetry)
                VALUES (@SessionID, @WordID, @Type, @Answer, @IsCorrect, @IsRetry)";

            using (SqlCommand cmd = new SqlCommand(sql, conn, tx))
            {
                cmd.Parameters.Add("@SessionID", SqlDbType.Int).Value = sessionId;
                SqlParameter wordId = cmd.Parameters.Add("@WordID", SqlDbType.Int);
                SqlParameter type = cmd.Parameters.Add("@Type", SqlDbType.NVarChar, 20);
                SqlParameter answer = cmd.Parameters.Add("@Answer", SqlDbType.NVarChar, 200);
                SqlParameter isCorrect = cmd.Parameters.Add("@IsCorrect", SqlDbType.Bit);
                SqlParameter isRetry = cmd.Parameters.Add("@IsRetry", SqlDbType.Bit);

                foreach (QuizAnswer a in result.Answers)
                {
                    wordId.Value = a.WordID;
                    type.Value = a.QuestionType.ToString();
                    string text = a.UserAnswer ?? string.Empty;
                    answer.Value = text.Length > 200 ? text.Substring(0, 200) : text;
                    isCorrect.Value = a.IsCorrect;
                    isRetry.Value = a.IsRetry;
                    cmd.ExecuteNonQuery();
                }
            }
        }

        /// <summary>
        /// Puanı ekler, seviyeyi puandan yeniden hesaplar, seriyi günceller (günde en fazla 1 artar)
        /// </summary>
        private static void UpdateGoals(SqlConnection conn, SqlTransaction tx, QuizResult result, QuizSummary summary)
        {
            const string sql = @"
                DECLARE @OldPoints INT = (SELECT ISNULL(TotalPoints, 0) FROM dbo.DailyGoals WHERE UserID = @UserID);

                UPDATE dbo.DailyGoals
                SET TotalPoints = ISNULL(TotalPoints, 0) + @Score,
                    UserLevel = 1 + (ISNULL(TotalPoints, 0) + @Score) / @PointsPerLevel,
                    CurrentStreak = CASE
                        WHEN LastStudyDate = CAST(GETDATE() AS DATE) THEN CurrentStreak
                        WHEN LastStudyDate = CAST(DATEADD(DAY, -1, GETDATE()) AS DATE) THEN CurrentStreak + 1
                        ELSE 1 END,
                    LastStudyDate = CAST(GETDATE() AS DATE)
                WHERE UserID = @UserID;

                SELECT ISNULL(@OldPoints, 0), TotalPoints, CurrentStreak FROM dbo.DailyGoals WHERE UserID = @UserID;";

            using (SqlCommand cmd = new SqlCommand(sql, conn, tx))
            {
                cmd.Parameters.AddWithValue("@UserID", result.UserID);
                cmd.Parameters.AddWithValue("@Score", result.Score);
                cmd.Parameters.AddWithValue("@PointsPerLevel", LevelCalculator.PointsPerLevel);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (!reader.Read()) throw new InvalidOperationException("Kullanıcı hedef kaydı bulunamadı.");
                    summary.OldLevel = LevelCalculator.GetLevel(reader.GetInt32(0));
                    summary.TotalPoints = reader.GetInt32(1);
                    summary.NewLevel = LevelCalculator.GetLevel(summary.TotalPoints);
                    summary.Streak = reader.GetInt32(2);
                }
            }
        }

        /// <summary>
        /// Koşulu sağlanan ve daha önce kazanılmamış rozetleri verir
        /// </summary>
        private static void AwardBadges(SqlConnection conn, SqlTransaction tx, QuizResult result, QuizSummary summary)
        {
            const string sql = @"
                DECLARE @Sessions INT = (SELECT COUNT(*) FROM dbo.QuizSessions WHERE UserID = @UserID);
                DECLARE @Streak INT = (SELECT CurrentStreak FROM dbo.DailyGoals WHERE UserID = @UserID);
                DECLARE @Learned INT = (SELECT COUNT(*) FROM dbo.UserProgress WHERE UserID = @UserID AND RepetitionCount >= 1);
                DECLARE @New TABLE (BadgeID INT);

                INSERT INTO dbo.UserBadges (UserID, BadgeID)
                OUTPUT inserted.BadgeID INTO @New
                SELECT @UserID, b.BadgeID
                FROM dbo.Badges b
                WHERE NOT EXISTS (SELECT 1 FROM dbo.UserBadges ub WHERE ub.UserID = @UserID AND ub.BadgeID = b.BadgeID)
                  AND (   (b.Code = 'FIRST_QUIZ'   AND @Sessions >= b.RequiredValue)
                       OR (b.Code = 'PERFECT_QUIZ' AND @Perfect = 1)
                       OR (b.Code LIKE 'STREAK[_]%' AND @Streak >= b.RequiredValue)
                       OR (b.Code LIKE 'WORDS[_]%'  AND @Learned >= b.RequiredValue));

                SELECT b.Name FROM @New n JOIN dbo.Badges b ON b.BadgeID = n.BadgeID;";

            using (SqlCommand cmd = new SqlCommand(sql, conn, tx))
            {
                cmd.Parameters.AddWithValue("@UserID", result.UserID);
                cmd.Parameters.AddWithValue("@Perfect", result.IsPerfect);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read()) summary.NewBadges.Add(reader.GetString(0));
                }
            }
        }
    }
}
