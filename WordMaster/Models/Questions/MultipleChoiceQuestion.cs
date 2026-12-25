using System;
using System.Collections.Generic;
using System.Linq;

namespace WordMaster.Models.Questions
{
    /// <summary>
    /// Çoktan seçmeli soru: İngilizce kelime verilir, Türkçe anlamı seçilir
    /// </summary>
    public class MultipleChoiceQuestion : Question
    {
        private readonly List<string> _options;

        public MultipleChoiceQuestion(Word word, IEnumerable<string> wrongOptions, Random random)
            : base(word)
        {
            if (wrongOptions == null) throw new ArgumentNullException("wrongOptions");
            if (random == null) throw new ArgumentNullException("random");

            _options = wrongOptions
                .Where(o => !string.IsNullOrWhiteSpace(o) && !string.Equals(o, word.TurkishMeaning, StringComparison.OrdinalIgnoreCase))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();
            _options.Add(word.TurkishMeaning);
            _options = _options.OrderBy(o => random.Next()).ToList(); // Şıkları karıştır
        }

        public IReadOnlyList<string> Options
        {
            get { return _options; }
        }

        public override QuestionType Type
        {
            get { return QuestionType.MultipleChoice; }
        }

        public override string Prompt
        {
            get { return "Bu kelimenin anlamı ne?"; }
        }

        public override string DisplayText
        {
            get { return Word.EnglishWord; }
        }

        public override string CorrectAnswer
        {
            get { return Word.TurkishMeaning; }
        }
    }
}
