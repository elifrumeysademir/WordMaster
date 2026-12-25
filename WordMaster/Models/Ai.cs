using System;
using System.Collections.Generic;

namespace WordMaster.Models
{
    /// <summary>
    /// Asistan sohbetindeki tek mesaj
    /// </summary>
    public class ChatMessage
    {
        public ChatMessage() { }

        public ChatMessage(bool fromUser, string text)
        {
            FromUser = fromUser;
            Text = text;
            CreatedAt = DateTime.Now;
        }

        public bool FromUser { get; set; }
        public string Text { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    /// <summary>
    /// Yapay zekanın bir kelime için ürettiği ek bilgiler
    /// </summary>
    public class WordEnrichment
    {
        public string word { get; set; }
        public string pronunciation { get; set; }
        public string definition { get; set; }
        public string example { get; set; }
    }

    /// <summary>
    /// Yapay zeka çağrısı başarısız olduğunda kullanıcıya gösterilecek anlaşılır mesajı taşır
    /// </summary>
    public class AiException : Exception
    {
        public AiException(string message, Exception inner = null) : base(message, inner) { }

        /// <summary>
        /// Kota/hız sınırı nedeniyle mi? (beklenip tekrar denenebilir)
        /// </summary>
        public bool IsRateLimit { get; set; }
    }

    /// <summary>
    /// Toplu zenginleştirme ilerlemesi
    /// </summary>
    public class EnrichProgress
    {
        public int Done { get; set; }
        public int Total { get; set; }
        public int Updated { get; set; }
        public string Message { get; set; }
    }
}
