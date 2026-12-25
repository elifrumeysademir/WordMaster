using System;

namespace WordMaster.Models
{
    /// <summary>
    /// Yönetici ekranında listelenen kullanıcı (şifre bilgisi taşımaz)
    /// </summary>
    public class UserAccount
    {
        public int UserID { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = "User";
        public DateTime? RegistrationDate { get; set; }
        public DateTime? LastLoginDate { get; set; }
        public int TotalPoints { get; set; }
        public string TargetLevel { get; set; } = "A1";
        public int LearnedWords { get; set; }

        public bool IsAdmin
        {
            get { return string.Equals(Role, "Admin", StringComparison.OrdinalIgnoreCase); }
        }

        /// <summary>Tabloda gösterilen rol</summary>
        public string RoleText
        {
            get { return IsAdmin ? "Yönetici" : "Öğrenci"; }
        }

        public string LastLoginText
        {
            get { return LastLoginDate.HasValue ? LastLoginDate.Value.ToString("dd.MM.yyyy HH:mm") : "-"; }
        }
    }
}
