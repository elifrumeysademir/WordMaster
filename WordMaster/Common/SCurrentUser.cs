namespace WordMaster.Common
{
    /// <summary>
    /// Oturum açan kullanıcının bilgilerini tutan sınıf
    /// </summary>
    public static class SCurrentUser
    {
        public static int UserID { get; set; }
        public static string Username { get; set; }
        public static int UserLevel { get; set; } = 1;
        public static int CurrentStreak { get; set; } = 0;
        public static int DailyWordCount { get; set; } = 10;

        /// <summary>
        /// Oturumu kapatır, tüm değerleri sıfırlar
        /// </summary>
        public static void Clear()
        {
            UserID = 0;
            Username = string.Empty;
            UserLevel = 1;
            CurrentStreak = 0;
            DailyWordCount = 10;
        }
    }
}