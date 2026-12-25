using System;
using System.Collections.Generic;
using System.Linq;

namespace WordMaster.Models.Questions
{
    /// <summary>
    /// Quiz soru türleri (QuizAnswers.QuestionType sütunuyla aynı adlar)
    /// </summary>
    public enum QuestionType
    {
        MultipleChoice,
        Typing,
        Voice
    }

    /// <summary>
    /// Tüm soru türlerinin ortak atası. Soru metni, doğru cevap ve kabul edilen cevaplar
    /// alt sınıflarda özelleşir (kalıtım ve çok biçimlilik).
    /// </summary>
    public abstract class Question
    {
        protected Question(Word word)
        {
            if (word == null) throw new ArgumentNullException("word");
            Word = word;
        }

        /// <summary>
        /// Sorunun ait olduğu kelime
        /// </summary>
        public Word Word { get; private set; }

        public abstract QuestionType Type { get; }

        /// <summary>
        /// Kullanıcıya gösterilen yönerge (ör. "Türkçe karşılığı nedir?")
        /// </summary>
        public abstract string Prompt { get; }

        /// <summary>
        /// Soru olarak ekranda gösterilen kelime
        /// </summary>
        public abstract string DisplayText { get; }

        /// <summary>
        /// Ekranda gösterilen doğru cevap
        /// </summary>
        public abstract string CorrectAnswer { get; }

        /// <summary>
        /// Doğru sayılan tüm cevaplar (varsayılan: yalnızca CorrectAnswer)
        /// </summary>
        protected virtual IEnumerable<string> AcceptedAnswers
        {
            get { return new[] { CorrectAnswer }; }
        }

        /// <summary>
        /// Cevabı kontrol eder. Büyük/küçük harf, baştaki/sondaki boşluk, noktalama
        /// ve İngilizcedeki "to", "a", "an", "the" ön ekleri önemsenmez.
        /// </summary>
        public bool IsCorrect(string answer)
        {
            string normalized = Normalize(answer);
            if (normalized.Length == 0) return false;
            return AcceptedAnswers.Any(a => string.Equals(Normalize(a), normalized, StringComparison.OrdinalIgnoreCase));
        }

        protected static string Normalize(string text)
        {
            if (text == null) return string.Empty;
            string result = text.Trim().TrimEnd('.', ',', '!', '?', ';').Trim().ToLowerInvariant();
            foreach (string prefix in new[] { "to ", "a ", "an ", "the " })
            {
                if (result.StartsWith(prefix, StringComparison.Ordinal))
                {
                    result = result.Substring(prefix.Length).Trim();
                    break;
                }
            }
            return result;
        }
    }

    /// <summary>
    /// Türkçe anlamı verip İngilizce cevap bekleyen sorular (yazmalı ve sesli) için ortak ata.
    /// Aynı Türkçe anlama sahip başka İngilizce kelimeler de doğru kabul edilir (ör. hasta: sick, patient).
    /// </summary>
    public abstract class EnglishAnswerQuestion : Question
    {
        private readonly List<string> _alternatives;

        protected EnglishAnswerQuestion(Word word, IEnumerable<string> alternatives) : base(word)
        {
            _alternatives = alternatives == null ? new List<string>() : alternatives.ToList();
        }

        public IReadOnlyList<string> Alternatives
        {
            get { return _alternatives; }
        }

        /// <summary>
        /// Türkçe anlam ve kelime türü, ör. "hasta (sıfat)"
        /// </summary>
        public override string DisplayText
        {
            get
            {
                string partOfSpeech = LanguageInfo.GetPartOfSpeechText(Word.PartOfSpeech);
                return partOfSpeech.Length == 0 ? Word.TurkishMeaning : Word.TurkishMeaning + " (" + partOfSpeech + ")";
            }
        }

        public override string CorrectAnswer
        {
            get { return Word.EnglishWord; }
        }

        protected override IEnumerable<string> AcceptedAnswers
        {
            get { return new[] { Word.EnglishWord }.Concat(_alternatives); }
        }
    }
}
