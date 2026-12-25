using System.Collections.Generic;

namespace WordMaster.Models.Questions
{
    /// <summary>
    /// Sesli soru: Türkçe anlam verilir, İngilizce kelime söylenir.
    /// Ses algılanamazsa sınırlı sayıda tekrar denenir, sonra yazmalı soruya dönülür.
    /// </summary>
    public class VoiceQuestion : EnglishAnswerQuestion
    {
        public const int MaxAttempts = 2;

        public VoiceQuestion(Word word, IEnumerable<string> alternatives = null) : base(word, alternatives)
        {
        }

        /// <summary>
        /// Ses algılanamayan deneme sayısı
        /// </summary>
        public int FailedAttempts { get; private set; }

        public override QuestionType Type
        {
            get { return QuestionType.Voice; }
        }

        public override string Prompt
        {
            get { return "İngilizcesini sesli söyle"; }
        }

        /// <summary>
        /// Başarısız denemeyi kaydeder. Tekrar deneme hakkı varsa true döner.
        /// </summary>
        public bool RegisterFailure()
        {
            FailedAttempts++;
            return FailedAttempts < MaxAttempts;
        }

        /// <summary>
        /// Ses tanıma işe yaramazsa aynı kelimenin yazmalı sorusunu üretir
        /// </summary>
        public TypingQuestion ToTypingQuestion()
        {
            return new TypingQuestion(Word, Alternatives);
        }
    }
}
