using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using WordMaster.Common;
using WordMaster.Interface;
using WordMaster.Models;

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
            // Hata yutulmaz: form kullanıcıya gerçek nedeni gösterir
            DataTable dt = new DataTable();
            using (SqlConnection conn = SConnection.GetConnection())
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
            return dt;
        }

        public List<Word> GetPlacementWords(CefrLevel level, int count)
        {
            const string sql = @"
                SELECT TOP (@Count) w.WordID, w.EnglishWord, w.TurkishMeaning, w.Definition, w.ExampleSentence,
                       w.Pronunciation, w.CefrLevel, w.PartOfSpeech, c.Name AS CategoryName
                FROM dbo.Words w
                LEFT JOIN dbo.Categories c ON c.CategoryID = w.CategoryID
                WHERE w.CreatedByUserID IS NULL AND w.CefrLevel = @Level
                ORDER BY NEWID()";

            DataTable dt = new DataTable();
            using (SqlConnection conn = SConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@Count", count);
                cmd.Parameters.AddWithValue("@Level", level.ToString());
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }

            List<Word> words = new List<Word>();
            foreach (DataRow row in dt.Rows) words.Add(Models.Questions.QuestionFactory.WordFromRow(row));
            return words;
        }

        /// <summary>
        /// Zayıf kelimeler: sık yanlış yapılan ve son cevabı yanlış olan kelimeler (pratik modu için)
        /// </summary>
        public DataTable GetWeakWords(int userId, int count)
        {
            string sql = @"
                SELECT TOP (@Count) w.WordID, w.EnglishWord, w.TurkishMeaning, w.Definition, w.ExampleSentence,
                       w.Pronunciation, w.CefrLevel, w.PartOfSpeech, c.Name AS CategoryName,
                       up.EaseFactor, up.Interval, up.RepetitionCount
                FROM dbo.UserProgress up
                JOIN dbo.Words w ON w.WordID = up.WordID
                LEFT JOIN dbo.Categories c ON c.CategoryID = w.CategoryID
                WHERE up.UserID = @UserID AND " + StatsService.WeakWordCondition + @"
                ORDER BY up.WrongCount - up.CorrectCount DESC, NEWID()";

            DataTable dt = new DataTable();
            using (SqlConnection conn = SConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@UserID", userId);
                cmd.Parameters.AddWithValue("@Count", count);
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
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
                                // Kayıt başlangıç değerleriyle oluştu; ilk cevap da aşağıda işlenir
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
                Log.Error("Kelime ilerlemesi kaydedilemedi", ex);
                return "Hata: " + ex.Message;
            }
        }

        /// <summary>
        /// Yanlış şıklar: önce aynı kelime türünden (isim/fiil/sıfat) rastgele Türkçe anlamlar.
        /// Sorulan İngilizce kelimenin diğer anlamları şık olarak çıkmaz (ör. book: kitap / rezervasyon yaptırmak).
        /// </summary>
        public List<string> GetWrongMeanings(Word word, int count)
        {
            if (word == null) throw new ArgumentNullException("word");

            const string query = @"
                SELECT TOP (@Count) t.TurkishMeaning
                FROM (SELECT TurkishMeaning,
                             MIN(CASE WHEN PartOfSpeech = @PartOfSpeech THEN 0 ELSE 1 END) AS Priority
                      FROM dbo.Words
                      WHERE CreatedByUserID IS NULL
                        AND TurkishMeaning NOT IN (SELECT TurkishMeaning FROM dbo.Words WHERE EnglishWord = @English)
                        AND TurkishMeaning <> @Correct
                      GROUP BY TurkishMeaning) t
                ORDER BY t.Priority, NEWID()";

            List<string> meanings = new List<string>();
            try
            {
                using (SqlConnection conn = SConnection.GetConnection())
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Count", count);
                    cmd.Parameters.AddWithValue("@English", word.EnglishWord);
                    cmd.Parameters.AddWithValue("@Correct", word.TurkishMeaning);
                    cmd.Parameters.AddWithValue("@PartOfSpeech",
                        string.IsNullOrWhiteSpace(word.PartOfSpeech) ? (object)DBNull.Value : word.PartOfSpeech);
                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read()) meanings.Add(reader.GetString(0));
                    }
                }
            }
            catch (SqlException ex)
            {
                Log.Warning("Yanlış şıklar okunamadı", ex);
                meanings.Clear(); // Şık bulunamazsa quiz yazmalı soruya geçer
            }
            return meanings;
        }

        public List<string> GetEnglishWordsForMeaning(string turkishMeaning)
        {
            List<string> words = new List<string>();
            if (string.IsNullOrWhiteSpace(turkishMeaning)) return words;
            try
            {
                using (SqlConnection conn = SConnection.GetConnection())
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT DISTINCT EnglishWord FROM dbo.Words WHERE TurkishMeaning = @Meaning", conn))
                {
                    cmd.Parameters.AddWithValue("@Meaning", turkishMeaning);
                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read()) words.Add(reader.GetString(0));
                    }
                }
            }
            catch (SqlException ex)
            {
                Log.Warning("Alternatif anlamlar okunamadı", ex);
                words.Clear(); // Alternatif bulunamazsa yalnızca kelimenin kendisi doğru kabul edilir
            }
            return words;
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
            catch (Exception ex)
            {
                Log.Warning("Kullanıcı istatistikleri okunamadı", ex);
                dt.Rows.Clear();
            }
            return dt;
        }
    }
}
