using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using WordMaster.Common;
using WordMaster.Interface;
using WordMaster.Models;

namespace WordMaster.Service
{
    /// <summary>
    /// Yapay zeka özellikleri. Kullanıcının seviyesi ve zorlandığı kelimeler bağlam olarak modele verilir;
    /// sohbet geçmişi AiChatHistory tablosunda saklanır.
    /// </summary>
    public class AssistantService : IAssistantService
    {
        private const int HistoryForContext = 12;
        private const int HistoryForDisplay = 40;

        private const string TutorPrompt =
            "Sen WordMaster uygulamasındaki İngilizce kelime öğretmenisin. Türkçe konuşan bir öğrenciye yardım ediyorsun. " +
            "Açıklamaları Türkçe yap, İngilizce örnek cümleler ver ve örneklerin Türkçe çevirisini parantez içinde yaz. " +
            "Kısa ve net ol: en fazla 6-8 satır. Madde işareti için '•' kullan, markdown başlığı veya ** kullanma. " +
            "Öğrencinin seviyesine uygun kelimeler seç. İngilizce öğrenimi dışındaki konularda kibarca konuya geri dön.";

        private readonly IAiService _ai;
        private readonly IStatsService _stats;
        private readonly JavaScriptSerializer _json = new JavaScriptSerializer();

        public AssistantService(IAiService ai, IStatsService stats)
        {
            if (ai == null) throw new ArgumentNullException("ai");
            _ai = ai;
            _stats = stats;
        }

        public bool IsAvailable { get { return _ai.IsConfigured; } }

        // ---------------- Kelime asistanı (sohbet) ----------------

        public List<ChatMessage> GetHistory(int userId)
        {
            const string sql = @"
                SELECT Role, Message, CreatedAt FROM (
                    SELECT TOP (@Count) ChatID, Role, Message, CreatedAt FROM dbo.AiChatHistory
                    WHERE UserID = @UserID ORDER BY ChatID DESC) t
                ORDER BY ChatID";

            List<ChatMessage> history = new List<ChatMessage>();
            using (SqlConnection conn = SConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@UserID", userId);
                cmd.Parameters.AddWithValue("@Count", HistoryForDisplay);
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        history.Add(new ChatMessage { FromUser = reader.GetString(0) == "user", Text = reader.GetString(1), CreatedAt = reader.GetDateTime(2) });
                    }
                }
            }
            return history;
        }

        public void ClearHistory(int userId)
        {
            using (SqlConnection conn = SConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand("DELETE FROM dbo.AiChatHistory WHERE UserID = @UserID", conn))
            {
                cmd.Parameters.AddWithValue("@UserID", userId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public async Task<string> ChatAsync(int userId, string message, CancellationToken cancellation)
        {
            if (string.IsNullOrWhiteSpace(message)) throw new ArgumentException("Mesaj boş olamaz.", "message");

            List<ChatMessage> context = GetHistory(userId);
            context = context.Skip(Math.Max(0, context.Count - HistoryForContext)).ToList();
            while (context.Count > 0 && !context[0].FromUser) context.RemoveAt(0);
            context.Add(new ChatMessage(true, message.Trim()));

            string reply = await _ai.GenerateAsync(TutorPrompt + "\n\n" + BuildLearnerProfile(userId), context, false, cancellation).ConfigureAwait(true);

            SaveMessage(userId, "user", message.Trim());
            SaveMessage(userId, "assistant", reply);
            return reply;
        }

        /// <summary>
        /// Öğrencinin seviyesi, ilerlemesi ve en çok zorlandığı kelimeler (modelin kişiselleştirmesi için)
        /// </summary>
        private string BuildLearnerProfile(int userId)
        {
            StringBuilder profile = new StringBuilder("Öğrenci bilgisi: ");
            profile.AppendFormat("çalıştığı seviye {0}, günlük hedef {1} kelime. ", SCurrentUser.TargetLevel, SCurrentUser.DailyWordCount);
            if (_stats == null) return profile.ToString();
            try
            {
                OverallStats overall = _stats.GetOverall(userId);
                profile.AppendFormat("Öğrendiği kelime sayısı {0}, doğruluk oranı %{1}. ", overall.LearnedWords, overall.AccuracyPercent);
                List<HardWord> hard = _stats.GetHardestWords(userId, 10);
                if (hard.Count > 0)
                {
                    profile.Append("En çok zorlandığı kelimeler: ");
                    profile.Append(string.Join(", ", hard.Select(h => h.EnglishWord + " (" + h.TurkishMeaning + ")")));
                    profile.Append(". Uygun olduğunda bu kelimeleri pekiştir.");
                }
            }
            catch (SqlException ex)
            {
                // İstatistik okunamazsa asistan genel modda çalışır
                Log.Warning("Asistan için öğrenci profili okunamadı", ex);
            }
            return profile.ToString();
        }

        private static void SaveMessage(int userId, string role, string text)
        {
            using (SqlConnection conn = SConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand("INSERT INTO dbo.AiChatHistory (UserID, Role, Message) VALUES (@UserID, @Role, @Message)", conn))
            {
                cmd.Parameters.AddWithValue("@UserID", userId);
                cmd.Parameters.AddWithValue("@Role", role);
                cmd.Parameters.AddWithValue("@Message", text);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // ---------------- Quiz: neden yanlış? ----------------

        public Task<string> ExplainMistakeAsync(Word word, string userAnswer, string correctAnswer, CancellationToken cancellation)
        {
            string prompt = string.Format(
                "Kelime: \"{0}\" = \"{1}\" ({2}, {3}). Öğrencinin cevabı: \"{4}\". Doğru cevap: \"{5}\".\n" +
                "Öğrencinin neden yanıldığını Türkçe, en fazla 3 kısa cümleyle açıkla. Varsa karıştırdığı kelimeyle farkını söyle, " +
                "bir kısa İngilizce örnek cümle (Türkçesiyle) ve akılda tutmak için bir ipucu ver. Markdown kullanma.",
                word.EnglishWord, word.TurkishMeaning, LanguageInfo.GetPartOfSpeechText(word.PartOfSpeech), word.CefrLevel,
                string.IsNullOrWhiteSpace(userAnswer) ? "(boş)" : userAnswer, correctAnswer);
            return _ai.GenerateAsync(TutorPrompt, new List<ChatMessage> { new ChatMessage(true, prompt) }, false, cancellation);
        }

        // ---------------- Kelime zenginleştirme ----------------

        public async Task<WordEnrichment> EnrichWordAsync(Word word, CancellationToken cancellation)
        {
            List<WordEnrichment> result = await EnrichWordsAsync(new List<Word> { word }, cancellation).ConfigureAwait(true);
            if (result.Count == 0) throw new AiException("Yapay zeka bu kelime için bilgi üretemedi.");
            return result[0];
        }

        public async Task<List<WordEnrichment>> EnrichWordsAsync(IList<Word> words, CancellationToken cancellation)
        {
            if (words == null || words.Count == 0) return new List<WordEnrichment>();

            StringBuilder list = new StringBuilder();
            foreach (Word word in words)
            {
                list.AppendFormat("- {0} | Türkçe: {1} | tür: {2} | seviye: {3}\n",
                    word.EnglishWord, word.TurkishMeaning, string.IsNullOrEmpty(word.PartOfSpeech) ? "?" : word.PartOfSpeech, word.CefrLevel);
            }

            string prompt =
                "Aşağıdaki İngilizce kelimelerin her biri için, verilen Türkçe anlamına ve CEFR seviyesine uygun bilgiler üret:\n" + list +
                "\nYalnızca şu biçimde bir JSON dizisi döndür (kelime sırası aynı olsun):\n" +
                "[{\"word\":\"...\",\"pronunciation\":\"/IPA/\",\"definition\":\"kısa ve basit İngilizce tanım (en fazla 12 kelime)\"," +
                "\"example\":\"seviyeye uygun, en fazla 12 kelimelik doğal bir İngilizce cümle\"}]";

            string json = await _ai.GenerateAsync("You are a precise lexicographer for English learners. Output valid JSON only.",
                new List<ChatMessage> { new ChatMessage(true, prompt) }, true, cancellation).ConfigureAwait(true);

            try
            {
                List<WordEnrichment> items = _json.Deserialize<List<WordEnrichment>>(StripCodeFence(json)) ?? new List<WordEnrichment>();
                return items.Where(i => i != null && !string.IsNullOrWhiteSpace(i.word)).Select(Clean).ToList();
            }
            catch (Exception ex)
            {
                throw new AiException("Yapay zeka yanıtı beklenen biçimde değildi, tekrar dene.", ex);
            }
        }

        private static WordEnrichment Clean(WordEnrichment item)
        {
            item.word = item.word.Trim();
            item.pronunciation = Limit(item.pronunciation, Word.PronunciationMaxLength);
            item.definition = Limit(item.definition, Word.DefinitionMaxLength);
            item.example = Limit(item.example, Word.ExampleMaxLength);
            return item;
        }

        private static string Limit(string text, int max)
        {
            if (string.IsNullOrWhiteSpace(text)) return string.Empty;
            text = text.Trim();
            return text.Length > max ? text.Substring(0, max) : text;
        }

        private static string StripCodeFence(string text)
        {
            text = text.Trim();
            if (!text.StartsWith("```")) return text;
            int start = text.IndexOf('\n');
            int end = text.LastIndexOf("```", StringComparison.Ordinal);
            return start > 0 && end > start ? text.Substring(start + 1, end - start - 1) : text.Trim('`');
        }

        // ---------------- Seviye testi yorumu ----------------

        public Task<string> PlacementAdviceAsync(PlacementTest test, CefrLevel? claimedLevel, CancellationToken cancellation)
        {
            StringBuilder prompt = new StringBuilder();
            prompt.AppendFormat("Öğrenci bir İngilizce kelime seviye testi çözdü ({0} test). ",
                test.Mode == PlacementMode.Verification ? test.ClaimedLevel + " seviyesi doğrulama" : "karma seviye");
            if (claimedLevel.HasValue) prompt.AppendFormat("Kendi tahmini: {0}. ", claimedLevel.Value);
            prompt.AppendFormat("Uygulamanın belirlediği seviye: {0}. Seviyelere göre sonuç: ", test.ResultLevel);
            prompt.Append(string.Join(", ", test.Scores.Select(s => s.Key + " " + s.Value.Correct + "/" + s.Value.Total)));
            if (test.Mistakes.Count > 0)
                prompt.Append(". Yanlış veya bilinmeyen kelimeler: " + string.Join(", ", test.Mistakes.Take(15).Select(w => w.EnglishWord + " (" + w.TurkishMeaning + ", " + w.PartOfSpeech + ")")));
            prompt.Append(".\nTürkçe, samimi ve motive edici 3 kısa cümleyle değerlendir: güçlü yanı, zorlandığı kelime türü/konu ve ilk hafta için somut bir öneri. Markdown kullanma.");
            return _ai.GenerateAsync(TutorPrompt, new List<ChatMessage> { new ChatMessage(true, prompt.ToString()) }, false, cancellation);
        }
    }
}
