using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using WordMaster.Common;
using WordMaster.Interface;
using WordMaster.Models;

namespace WordMaster.Service
{
    /// <summary>
    /// Dil seviyesi ilerlemesi, hedef seviye seçimi ve rozet listesi
    /// </summary>
    public class ProgressService : IProgressService
    {
        public List<LevelProgress> GetLevelProgress(int userId)
        {
            const string sql = @"
                SELECT w.CefrLevel,
                       COUNT(*) AS TotalWords,
                       SUM(CASE WHEN up.RepetitionCount >= 1 THEN 1 ELSE 0 END) AS LearnedWords,
                       SUM(CASE WHEN up.ProgressID IS NOT NULL THEN 1 ELSE 0 END) AS SeenWords
                FROM dbo.Words w
                LEFT JOIN dbo.UserProgress up ON up.WordID = w.WordID AND up.UserID = @UserID
                WHERE w.CreatedByUserID IS NULL OR w.CreatedByUserID = @UserID
                GROUP BY w.CefrLevel";

            Dictionary<CefrLevel, LevelProgress> byLevel = new Dictionary<CefrLevel, LevelProgress>();
            using (SqlConnection conn = SConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@UserID", userId);
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        CefrLevel level = LanguageInfo.ParseLevel(reader.GetString(0));
                        byLevel[level] = new LevelProgress
                        {
                            Level = level,
                            TotalWords = reader.GetInt32(1),
                            LearnedWords = reader.GetInt32(2),
                            SeenWords = reader.GetInt32(3)
                        };
                    }
                }
            }

            // A1-B2 her zaman listelenir; C1/C2 yalnızca kelimesi varsa
            List<LevelProgress> result = new List<LevelProgress>();
            foreach (CefrLevel level in Enum.GetValues(typeof(CefrLevel)).Cast<CefrLevel>())
            {
                LevelProgress progress;
                if (byLevel.TryGetValue(level, out progress)) result.Add(progress);
                else if (level <= CefrLevel.B2) result.Add(new LevelProgress { Level = level });
            }
            return result;
        }

        public void SetTargetLevel(int userId, CefrLevel level)
        {
            using (SqlConnection conn = SConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(
                "UPDATE dbo.DailyGoals SET TargetLevel = @Level WHERE UserID = @UserID", conn))
            {
                cmd.Parameters.AddWithValue("@Level", level.ToString());
                cmd.Parameters.AddWithValue("@UserID", userId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
            if (userId == SCurrentUser.UserID) SCurrentUser.TargetLevel = level.ToString();
        }

        public void CompleteOnboarding(int userId, int dailyWordCount, CefrLevel level)
        {
            if (dailyWordCount < 5 || dailyWordCount > 50) throw new ArgumentOutOfRangeException("dailyWordCount", "Günlük hedef 5 ile 50 arasında olmalı.");

            using (SqlConnection conn = SConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(@"
                UPDATE dbo.DailyGoals
                SET DailyWordCount = @Count, TargetLevel = @Level, OnboardingCompleted = 1
                WHERE UserID = @UserID", conn))
            {
                cmd.Parameters.AddWithValue("@Count", dailyWordCount);
                cmd.Parameters.AddWithValue("@Level", level.ToString());
                cmd.Parameters.AddWithValue("@UserID", userId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }

            if (userId == SCurrentUser.UserID)
            {
                SCurrentUser.DailyWordCount = dailyWordCount;
                SCurrentUser.TargetLevel = level.ToString();
                SCurrentUser.OnboardingCompleted = true;
            }
        }

        public List<Badge> GetBadges(int userId)
        {
            const string sql = @"
                SELECT b.Code, b.Name, b.Description, ub.EarnedAt
                FROM dbo.Badges b
                LEFT JOIN dbo.UserBadges ub ON ub.BadgeID = b.BadgeID AND ub.UserID = @UserID
                ORDER BY b.BadgeID";

            List<Badge> badges = new List<Badge>();
            using (SqlConnection conn = SConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@UserID", userId);
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        badges.Add(new Badge
                        {
                            Code = reader.GetString(0),
                            Name = reader.GetString(1),
                            Description = reader.IsDBNull(2) ? string.Empty : reader.GetString(2),
                            EarnedAt = reader.IsDBNull(3) ? (DateTime?)null : reader.GetDateTime(3)
                        });
                    }
                }
            }
            return badges;
        }
    }
}
