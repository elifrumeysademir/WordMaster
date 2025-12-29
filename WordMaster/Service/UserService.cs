using System;
using System.Data;
using System.Data.SqlClient;
using WordMaster.Common;
using WordMaster.Interface;

namespace WordMaster.Service
{
    /// <summary>
    /// Kullanıcı işlemleri için servis sınıfı
    /// </summary>
    public class UserService : IUserService
    {
        /// <summary>
        /// Yeni kullanıcı kaydı yapar
        /// </summary>
        public string RegisterUser(string username, string password, string email)
        {
            try
            {
                string hashedPassword = SPasswordHelper.HashPassword(password);

                using (SqlConnection conn = SConnection.GetConnection())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("dbo.sp_InsertUser", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Username", username);
                        cmd.Parameters.AddWithValue("@PasswordHash", hashedPassword);
                        cmd.Parameters.AddWithValue("@Email", email);

                        object result = cmd.ExecuteScalar();

                        if (result != null && result != DBNull.Value)
                        {
                            int userId = Convert.ToInt32(result);
                            if (userId > 0)
                            {
                                // Kayıt başarılı, hedefleri oluştur
                                LoadUserGoals(userId);
                                return "OK";
                            }
                        }
                        return "Kayıt başarısız: Kullanıcı adı veya e-posta zaten kullanılıyor.";
                    }
                }
            }
            catch (Exception ex)
            {
                return "Hata: " + ex.Message;
            }
        }

        /// <summary>
        /// Kullanıcı girişini kontrol eder
        /// </summary>
        public int LoginUser(string username, string password)
        {
            try
            {
                string hashedPassword = SPasswordHelper.HashPassword(password);

                using (SqlConnection conn = SConnection.GetConnection())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("dbo.sp_CheckUserLogin", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Username", username);
                        cmd.Parameters.AddWithValue("@PasswordHash", hashedPassword);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                int userId = reader.GetInt32(0);
                                SCurrentUser.UserID = userId;
                                SCurrentUser.Username = username;

                                // Giriş başarılı, hedefleri yükle
                                LoadUserGoals(userId);
                                return userId;
                            }
                        }
                    }
                }
                return -1; // Başarısız
            }
            catch (Exception)
            {
                return -1;
            }
        }

        /// <summary>
        /// Kullanıcının günlük hedeflerini yükler (DailyGoals tablosundan)
        /// </summary>
        public string LoadUserGoals(int userId)
        {
            try
            {
                using (SqlConnection conn = SConnection.GetConnection())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("dbo.sp_InsertOrUpdateDailyGoals", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@UserID", userId);
                        // Diğer parametreler NULL, sadece yükleme için

                        cmd.ExecuteNonQuery();

                        // Şimdi hedefleri oku ve SCurrentUser'a ata
                        using (SqlCommand readCmd = new SqlCommand("SELECT DailyWordCount, CurrentStreak, UserLevel FROM dbo.DailyGoals WHERE UserID = @UserID", conn))
                        {
                            readCmd.Parameters.AddWithValue("@UserID", userId);
                            using (SqlDataReader reader = readCmd.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    SCurrentUser.DailyWordCount = reader.GetInt32(0);
                                    SCurrentUser.CurrentStreak = reader.GetInt32(1);
                                    SCurrentUser.UserLevel = reader.GetInt32(2);
                                }
                            }
                        }
                    }
                }
                return "OK";
            }
            catch (Exception ex)
            {
                return "Hata: " + ex.Message;
            }
        }
    }
}