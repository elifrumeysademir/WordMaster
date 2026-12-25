using System;
using System.Data;
using System.Data.SqlClient;
using WordMaster.Common;
using WordMaster.Interface;
using WordMaster.Models;

namespace WordMaster.Service
{
    /// <summary>
    /// Kayıt, giriş ve oturum bilgilerinin yüklenmesi
    /// </summary>
    public class UserService : IUserService
    {
        public string RegisterUser(string username, string password, string email)
        {
            if (string.IsNullOrWhiteSpace(password) || password.Length < 6)
                return "Şifre en az 6 karakter olmalı.";

            try
            {
                using (SqlConnection conn = SConnection.GetConnection())
                using (SqlCommand cmd = new SqlCommand("dbo.sp_InsertUser", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Username", username);
                    cmd.Parameters.AddWithValue("@PasswordHash", SPasswordHelper.HashPassword(password));
                    cmd.Parameters.AddWithValue("@Email", email);
                    conn.Open();

                    object result = cmd.ExecuteScalar();
                    if (result == null || result == DBNull.Value || Convert.ToInt32(result) <= 0)
                        return "Kayıt başarısız oldu.";

                    EnsureGoals(conn, Convert.ToInt32(result));
                    return "OK";
                }
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                // UNIQUE kısıtı: aynı kullanıcı adı veya e-posta
                return "Bu kullanıcı adı veya e-posta zaten kullanılıyor.";
            }
        }

        /// <summary>
        /// Şifre C# tarafında doğrulanır (tuzlu PBKDF2). Eski SHA256 kayıtlar girişte yenilenir.
        /// Veritabanı hatası gizlenmez, çağıran forma iletilir.
        /// </summary>
        public int LoginUser(string username, string password)
        {
            int userId;
            using (SqlConnection conn = SConnection.GetConnection())
            {
                conn.Open();

                string storedHash;
                string role;
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT UserID, PasswordHash, Role FROM dbo.Users WHERE Username = @Username", conn))
                {
                    cmd.Parameters.AddWithValue("@Username", username);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read()) return -1;
                        userId = reader.GetInt32(0);
                        storedHash = reader.GetString(1);
                        role = reader.GetString(2);
                    }
                }

                if (!SPasswordHelper.VerifyPassword(password, storedHash)) return -1;

                string upgradeSql = SPasswordHelper.NeedsUpgrade(storedHash)
                    ? "UPDATE dbo.Users SET PasswordHash = @Hash, LastLoginDate = GETDATE() WHERE UserID = @UserID"
                    : "UPDATE dbo.Users SET LastLoginDate = GETDATE() WHERE UserID = @UserID";
                using (SqlCommand cmd = new SqlCommand(upgradeSql, conn))
                {
                    cmd.Parameters.AddWithValue("@UserID", userId);
                    cmd.Parameters.AddWithValue("@Hash", SPasswordHelper.HashPassword(password));
                    cmd.ExecuteNonQuery();
                }

                SCurrentUser.UserID = userId;
                SCurrentUser.Username = username;
                SCurrentUser.IsAdmin = string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase);
                EnsureGoals(conn, userId);
            }

            LoadUserGoals(userId);
            return userId;
        }

        public string ChangePassword(int userId, string currentPassword, string newPassword)
        {
            if (string.IsNullOrEmpty(currentPassword)) return "Mevcut şifreni yaz.";
            if (string.IsNullOrWhiteSpace(newPassword) || newPassword.Length < 6) return "Yeni şifre en az 6 karakter olmalı.";
            if (newPassword == currentPassword) return "Yeni şifre eskisinden farklı olmalı.";

            string storedHash = Db.Scalar<string>("SELECT PasswordHash FROM dbo.Users WHERE UserID = @Id", Db.P("@Id", userId));
            if (storedHash == null) return "Kullanıcı bulunamadı.";
            if (!SPasswordHelper.VerifyPassword(currentPassword, storedHash)) return "Mevcut şifre yanlış.";

            Db.Execute("UPDATE dbo.Users SET PasswordHash = @Hash WHERE UserID = @Id",
                Db.P("@Hash", SPasswordHelper.HashPassword(newPassword)), Db.P("@Id", userId));
            Log.Info("Şifre değiştirildi");
            return "OK";
        }

        public void LoadUserGoals(int userId)
        {
            const string sql = @"
                SELECT DailyWordCount, CurrentStreak, ISNULL(TotalPoints, 0), TargetLevel,
                       CASE WHEN LastStudyDate = CAST(GETDATE() AS DATE) THEN 1 ELSE 0 END AS StudiedToday,
                       CASE WHEN LastStudyDate >= CAST(DATEADD(DAY, -1, GETDATE()) AS DATE) THEN 1 ELSE 0 END AS StreakAlive,
                       OnboardingCompleted
                FROM dbo.DailyGoals WHERE UserID = @UserID";

            using (SqlConnection conn = SConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@UserID", userId);
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (!reader.Read()) return;
                    SCurrentUser.DailyWordCount = reader.IsDBNull(0) ? 10 : reader.GetInt32(0);
                    // Dün ve bugün çalışılmadıysa seri bozulmuştur; kayıttaki eski değer gösterilmez
                    bool streakAlive = reader.GetInt32(5) == 1;
                    SCurrentUser.CurrentStreak = streakAlive && !reader.IsDBNull(1) ? reader.GetInt32(1) : 0;
                    SCurrentUser.StudiedToday = reader.GetInt32(4) == 1;
                    SCurrentUser.OnboardingCompleted = reader.GetBoolean(6);
                    SCurrentUser.TotalPoints = reader.GetInt32(2);
                    SCurrentUser.UserLevel = LevelCalculator.GetLevel(SCurrentUser.TotalPoints);
                    SCurrentUser.TargetLevel = LanguageInfo.ParseLevel(reader.GetString(3)).ToString();
                }
            }
        }

        /// <summary>
        /// Kullanıcının DailyGoals kaydı yoksa varsayılan değerlerle oluşturur
        /// </summary>
        private static void EnsureGoals(SqlConnection conn, int userId)
        {
            using (SqlCommand cmd = new SqlCommand("dbo.sp_InsertOrUpdateDailyGoals", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UserID", userId);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
