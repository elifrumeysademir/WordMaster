using System;
using System.Collections.Generic;
using System.Data;
using WordMaster.Interface;

namespace WordMaster.Models.Questions
{
    /// <summary>
    /// Kelimeden rastgele türde soru üretir
    /// </summary>
    public static class QuestionFactory
    {
        /// <summary>
        /// Veritabanından gelen satırı Word modeline çevirir
        /// </summary>
        public static Word WordFromRow(DataRow row)
        {
            return new Word
            {
                WordID = Convert.ToInt32(row["WordID"]),
                EnglishWord = GetText(row, "EnglishWord"),
                TurkishMeaning = GetText(row, "TurkishMeaning"),
                Definition = GetText(row, "Definition"),
                ExampleSentence = GetText(row, "ExampleSentence"),
                Pronunciation = GetText(row, "Pronunciation"),
                PartOfSpeech = GetText(row, "PartOfSpeech"),
                CategoryName = GetText(row, "CategoryName"),
                CefrLevel = LanguageInfo.ParseLevel(GetText(row, "CefrLevel"))
            };
        }

        /// <summary>
        /// Rastgele soru türü seçer. Mikrofon yoksa sesli soru üretilmez;
        /// yanlış şık bulunamazsa çoktan seçmeli yerine yazmalı soru döner.
        /// </summary>
        public static Question Create(Word word, IWordService wordService, bool voiceAvailable, Random random)
        {
            int typeCount = voiceAvailable ? 3 : 2;
            QuestionType type = (QuestionType)random.Next(0, typeCount);

            if (type == QuestionType.MultipleChoice)
            {
                List<string> wrongOptions = wordService.GetWrongMeanings(word, 3);
                if (wrongOptions.Count > 0) return new MultipleChoiceQuestion(word, wrongOptions, random);
            }

            List<string> alternatives = wordService.GetEnglishWordsForMeaning(word.TurkishMeaning);
            if (type == QuestionType.Voice) return new VoiceQuestion(word, alternatives);
            return new TypingQuestion(word, alternatives);
        }

        private static string GetText(DataRow row, string column)
        {
            if (!row.Table.Columns.Contains(column) || row.IsNull(column)) return string.Empty;
            return Convert.ToString(row[column]);
        }
    }
}
