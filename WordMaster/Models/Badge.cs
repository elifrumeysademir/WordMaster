using System;

namespace WordMaster.Models
{
    /// <summary>
    /// Rozet ve kullanıcının kazanıp kazanmadığı
    /// </summary>
    public class Badge
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public DateTime? EarnedAt { get; set; }

        public bool IsEarned
        {
            get { return EarnedAt.HasValue; }
        }
    }
}
