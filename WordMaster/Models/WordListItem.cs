using System;

namespace WordMaster.Models
{
    /// <summary>
    /// Kelime listesinde gösterilen kelime: Word bilgilerine ek olarak kullanıcının ilerlemesini taşır
    /// </summary>
    public class WordListItem : Word
    {
        public int? RepetitionCount { get; set; }
        public int CorrectCount { get; set; }
        public int WrongCount { get; set; }
        public DateTime? NextReviewDate { get; set; }

        /// <summary>
        /// Yeni / Tekrar gerekiyor / Öğreniliyor / Öğrenildi
        /// </summary>
        public string Status
        {
            get
            {
                if (!RepetitionCount.HasValue) return "Yeni";
                if (RepetitionCount.Value == 0) return "Tekrar gerekiyor";
                if (RepetitionCount.Value < 3) return "Öğreniliyor";
                return "Öğrenildi";
            }
        }
    }
}
