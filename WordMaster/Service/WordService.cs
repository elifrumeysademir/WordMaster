using System;
using System.Data;
using System.Data.SqlClient;
using WordMaster.Common;
using WordMaster.Interface;

namespace WordMaster.Service
{
    /// <summary>
    /// Kelime öğrenme ve SRS işlemleri için servis sınıfı
    /// </summary>
    public class WordService : IWordService
    {
        /// <summary>
        /// SRS'ye göre günlük kelimeleri getirir
        /// </summary>
        public DataTable GetDailyWords(int userId, int count = 10)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection conn = SConnection.GetConnection())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("dbo.sp_GetDailyWords", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@UserID", userId);
                        cmd.Parameters.AddWithValue("@Count", count);

                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }
                    }
                }
            }
            catch (Exception)
            {
                dt.Rows.Clear();
            }
            return dt;
        }

        /// <summary>
        /// SM-2 algoritmasına göre progress günceller
        /// Quality: 0-5 (0: tamamen yanlış, 5: mükemmel hatırlama)
        /// </summary>
        public string UpdateWordProgress(int userId, int wordId, int quality)
        {
            try
            {
                if (quality < 0 || quality > 5) return "Kalite skoru 0-5 arası olmalı.";

                // Önce mevcut progress'i al
                int repetition = 0;
                double easeFactor = 2.5;
                int interval = 1;

                using (SqlConnection conn = SConnection.GetConnection())
                {
                    conn.Open();

                    string selectQuery = @"SELECT RepetitionCount, EaseFactor, Interval 
                                           FROM dbo.UserProgress 
                                           WHERE UserID = @UserID AND WordID = @WordID";

                    using (SqlCommand cmd = new SqlCommand(selectQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@UserID", userId);
                        cmd.Parameters.AddWithValue("@WordID", wordId);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                repetition = reader.GetInt32(0);
                                easeFactor = reader.GetDouble(1);
                                interval = reader.GetInt32(2);
                            }
                            else
                            {
                                // İlk kez görüyorsa yeni kayıt oluştur
                                reader.Close();
                                string insertQuery = @"INSERT INTO dbo.UserProgress (UserID, WordID, RepetitionCount, EaseFactor, Interval, NextReviewDate)
                                                       VALUES (@UserID, @WordID, 0, 2.5, 1, GETDATE())";
                                using (SqlCommand insertCmd = new SqlCommand(insertQuery, conn))
                                {
                                    insertCmd.Parameters.AddWithValue("@UserID", userId);
                                    insertCmd.Parameters.AddWithValue("@WordID", wordId);
                                    insertCmd.ExecuteNonQuery();
                                }
                                return "OK"; // İlk kayıt yapıldı, algoritma sonraki sefer çalışacak
                            }
                        }
                    }

                    // SM-2 Algoritması
                    if (quality >= 3)
                    {
                        if (repetition == 0)
                            interval = 1;
                        else if (repetition == 1)
                            interval = 6;
                        else
                            interval = (int)Math.Round(interval * easeFactor);

                        repetition++;
                    }
                    else
                    {
                        repetition = 0;
                        interval = 1;
                    }

                    easeFactor = Math.Max(1.3, easeFactor + 0.1 - (5.0 - quality) * (0.08 + (5.0 - quality) * 0.02));

                    DateTime nextReviewDate = DateTime.Today.AddDays(interval);

                    // Güncelle
                    using (SqlCommand updateCmd = new SqlCommand("dbo.sp_UpdateProgress", conn))
                    {
                        updateCmd.CommandType = CommandType.StoredProcedure;
                        updateCmd.Parameters.AddWithValue("@UserID", userId);
                        updateCmd.Parameters.AddWithValue("@WordID", wordId);
                        updateCmd.Parameters.AddWithValue("@Quality", quality);
                        updateCmd.Parameters.AddWithValue("@NewRepetitionCount", repetition);
                        updateCmd.Parameters.AddWithValue("@NewEaseFactor", easeFactor);
                        updateCmd.Parameters.AddWithValue("@NewInterval", interval);
                        updateCmd.Parameters.AddWithValue("@NewNextReviewDate", nextReviewDate);

                        updateCmd.ExecuteNonQuery();
                    }
                }
                return "OK";
            }
            catch (Exception ex)
            {
                return "Hata: " + ex.Message;
            }
        }

        /// <summary>
        /// Kullanıcı istatistiklerini getirir
        /// </summary>
        public DataTable GetUserStatistics(int userId)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection conn = SConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"
                        SELECT 
                            COUNT(*) AS TotalReviewed,
                            SUM(CorrectCount) AS TotalCorrect,
                            SUM(WrongCount) AS TotalWrong,
                            CAST(SUM(CorrectCount) AS FLOAT) / NULLIF(SUM(CorrectCount) + SUM(WrongCount), 0) * 100 AS AccuracyRate
                        FROM dbo.UserProgress
                        WHERE UserID = @UserID";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@UserID", userId);
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }
                    }
                }
            }
            catch (Exception)
            {
                dt.Rows.Clear();
            }
            return dt;
        }
    }
}
