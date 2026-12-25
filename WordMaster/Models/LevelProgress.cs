namespace WordMaster.Models
{
    /// <summary>
    /// Kullanıcının bir dil seviyesindeki ilerlemesi
    /// </summary>
    public class LevelProgress
    {
        public CefrLevel Level { get; set; }
        public int TotalWords { get; set; }

        /// <summary>
        /// En az bir kez doğru bilinip tekrar sırasına giren kelimeler
        /// </summary>
        public int LearnedWords { get; set; }

        /// <summary>
        /// Kullanıcının en az bir kez gördüğü kelimeler
        /// </summary>
        public int SeenWords { get; set; }

        public int Percent
        {
            get { return TotalWords == 0 ? 0 : LearnedWords * 100 / TotalWords; }
        }

        public string Title
        {
            get { return LanguageInfo.GetLevelTitle(Level); }
        }
    }
}
