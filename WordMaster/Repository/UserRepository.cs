using System;
using System.Data;
using WordMaster.Common;
using WordMaster.Models;

namespace WordMaster.Repository
{
    /// <summary>
    /// Users tablosu (yönetici işlemleri). Kayıt ekleme giriş ekranındaki sp_InsertUser ile yapılır.
    /// </summary>
    public class UserRepository : RepositoryBase<UserAccount, int>
    {
        protected override string TableName { get { return "dbo.Users"; } }

        protected override string KeyColumn { get { return "UserID"; } }

        protected override string SelectSql
        {
            get
            {
                return @"SELECT t.UserID, t.Username, t.Email, t.Role, t.RegistrationDate, t.LastLoginDate,
                                ISNULL(g.TotalPoints, 0) AS TotalPoints, ISNULL(g.TargetLevel, 'A1') AS TargetLevel,
                                (SELECT COUNT(*) FROM dbo.UserProgress up WHERE up.UserID = t.UserID AND up.RepetitionCount >= 3) AS LearnedWords
                         FROM dbo.Users t LEFT JOIN dbo.DailyGoals g ON g.UserID = t.UserID";
            }
        }

        protected override string OrderBy { get { return "t.Role, t.Username"; } }

        protected override UserAccount Map(IDataRecord record)
        {
            return new UserAccount
            {
                UserID = record.Get<int>("UserID"),
                Username = record.Get<string>("Username") ?? string.Empty,
                Email = record.Get<string>("Email") ?? string.Empty,
                Role = record.Get<string>("Role") ?? "User",
                RegistrationDate = record.Get<DateTime?>("RegistrationDate"),
                LastLoginDate = record.Get<DateTime?>("LastLoginDate"),
                TotalPoints = record.Get<int>("TotalPoints"),
                TargetLevel = record.Get<string>("TargetLevel") ?? "A1",
                LearnedWords = record.Get<int>("LearnedWords")
            };
        }

        public override int Insert(UserAccount entity)
        {
            throw new NotSupportedException("Kullanıcılar kayıt ekranından eklenir.");
        }

        /// <summary>Yalnızca e-posta ve rol güncellenir</summary>
        public override void Update(UserAccount user)
        {
            Db.Execute("UPDATE dbo.Users SET Email = @Email, Role = @Role WHERE UserID = @Id",
                Db.P("@Email", user.Email), Db.P("@Role", user.IsAdmin ? "Admin" : "User"), Db.P("@Id", user.UserID));
        }

        public void SetPasswordHash(int userId, string passwordHash)
        {
            Db.Execute("UPDATE dbo.Users SET PasswordHash = @Hash WHERE UserID = @Id", Db.P("@Hash", passwordHash), Db.P("@Id", userId));
        }

        public int CountAdmins()
        {
            return Db.Scalar<int>("SELECT COUNT(*) FROM dbo.Users WHERE Role = 'Admin'");
        }

        /// <summary>
        /// Kullanıcıyı bağlı tüm kayıtlarıyla birlikte tek transaction içinde siler
        /// </summary>
        public override void Delete(int id)
        {
            string[] statements =
            {
                "DELETE FROM dbo.AiChatHistory WHERE UserID = @Id",
                "DELETE FROM dbo.UserBadges WHERE UserID = @Id",
                "DELETE FROM dbo.QuizSessions WHERE UserID = @Id",
                "DELETE FROM dbo.UserProgress WHERE UserID = @Id",
                "DELETE FROM dbo.DailyGoals WHERE UserID = @Id",
                "DELETE FROM dbo.Words WHERE CreatedByUserID = @Id",
                "DELETE FROM dbo.Users WHERE UserID = @Id"
            };
            Db.InTransaction((conn, tx) =>
            {
                foreach (string sql in statements)
                {
                    using (var cmd = Db.CreateCommand(sql, conn, tx, Db.P("@Id", id)))
                        cmd.ExecuteNonQuery();
                }
                return statements.Length;
            });
        }
    }
}
