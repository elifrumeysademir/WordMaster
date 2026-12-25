using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using WordMaster.Models;

namespace WordMaster.Interface
{
    /// <summary>
    /// Büyük dil modeli sağlayıcısı (Gemini). Farklı bir sağlayıcıya geçmek için yalnızca bu arayüzün
    /// yeni bir uygulaması yazılır; ekranlar değişmez.
    /// </summary>
    public interface IAiService
    {
        /// <summary>
        /// API anahtarı tanımlı mı?
        /// </summary>
        bool IsConfigured { get; }

        /// <summary>
        /// Sistem yönergesi ve konuşma geçmişiyle yanıt üretir. json true ise yanıt JSON biçiminde istenir.
        /// </summary>
        Task<string> GenerateAsync(string systemPrompt, IList<ChatMessage> messages, bool json, CancellationToken cancellation);
    }

    /// <summary>
    /// Uygulamanın yapay zeka özellikleri: kelime asistanı, yanlış açıklama, kelime zenginleştirme, seviye yorumu
    /// </summary>
    public interface IAssistantService
    {
        bool IsAvailable { get; }

        List<ChatMessage> GetHistory(int userId);
        void ClearHistory(int userId);
        Task<string> ChatAsync(int userId, string message, CancellationToken cancellation);

        Task<string> ExplainMistakeAsync(Word word, string userAnswer, string correctAnswer, CancellationToken cancellation);

        Task<WordEnrichment> EnrichWordAsync(Word word, CancellationToken cancellation);

        Task<List<WordEnrichment>> EnrichWordsAsync(IList<Word> words, CancellationToken cancellation);

        Task<string> PlacementAdviceAsync(PlacementTest test, CefrLevel? claimedLevel, CancellationToken cancellation);
    }
}
