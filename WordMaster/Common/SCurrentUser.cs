namespace WordMaster.Common
{
    /// <summary>
    /// Oturum açan kullanıcının bilgilerini tutan sınıf
    /// </summary>
    public static class SCurrentUser
    {
        public static int UserID { get; set; }
        public static string Username { get; set; }
        public static bool IsAdmin { get; set; }
        public static int UserLevel { get; set; } = 1;
        public static int TotalPoints { get; set; }
        public static int CurrentStreak { get; set; }

        /// <summary>
        /// Bugün en az bir quiz tamamlandı mı?
        /// </summary>
        public static bool StudiedToday { get; set; }

        /// <summary>
        /// İlk açılış adımları (günlük hedef ve seviye seçimi) tamamlandı mı?
        /// </summary>
        public static bool OnboardingCompleted { get; set; } = true;
        public static int DailyWordCount { get; set; } = 10;

        /// <summary>
        /// Kullanıcının çalıştığı dil seviyesi (A1, A2, B1, B2...)
        /// </summary>
        public static string TargetLevel { get; set; } = "A1";

        /// <summary>
        /// Oturumu kapatır, tüm değerleri sıfırlar
        /// </summary>
        public static void Clear()
        {
            UserID = 0;
            Username = string.Empty;
            IsAdmin = false;
            UserLevel = 1;
            TotalPoints = 0;
            CurrentStreak = 0;
            StudiedToday = false;
            OnboardingCompleted = true;
            DailyWordCount = 10;
            TargetLevel = "A1";
        }
    }
}
