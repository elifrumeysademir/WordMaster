using System.Collections.Generic;

namespace WordMaster.Models.Questions
{
    /// <summary>
    /// Yazarak cevaplanan soru: Türkçe anlam verilir, İngilizce kelime yazılır
    /// </summary>
    public class TypingQuestion : EnglishAnswerQuestion
    {
        public TypingQuestion(Word word, IEnumerable<string> alternatives = null) : base(word, alternatives)
        {
        }

        public override QuestionType Type
        {
            get { return QuestionType.Typing; }
        }

        public override string Prompt
        {
            get { return "İngilizcesini yaz"; }
        }
    }
}
