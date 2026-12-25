using System;
using System.Collections.Generic;

namespace WordMaster.Models
{
    /// <summary>
    /// Dil seviyeleri ve kelime türleri için görünen adlar
    /// </summary>
    public static class LanguageInfo
    {
        private static readonly Dictionary<CefrLevel, string> LevelTitles = new Dictionary<CefrLevel, string>
        {
            { CefrLevel.A1, "Başlangıç" },
            { CefrLevel.A2, "Temel" },
            { CefrLevel.B1, "Orta" },
            { CefrLevel.B2, "Orta Üstü" },
            { CefrLevel.C1, "İleri" },
            { CefrLevel.C2, "Uzman" }
        };

        private static readonly Dictionary<string, string> PartOfSpeechTitles = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "noun", "isim" },
            { "verb", "fiil" },
            { "adjective", "sıfat" },
            { "adverb", "zarf" },
            { "pronoun", "zamir" },
            { "preposition", "edat" },
            { "conjunction", "bağlaç" }
        };

        public static string GetLevelTitle(CefrLevel level)
        {
            return LevelTitles[level];
        }

        public static CefrLevel ParseLevel(string text)
        {
            CefrLevel level;
            return Enum.TryParse(text, true, out level) ? level : CefrLevel.A1;
        }

        public static string GetPartOfSpeechText(string partOfSpeech)
        {
            string title;
            if (string.IsNullOrWhiteSpace(partOfSpeech)) return string.Empty;
            return PartOfSpeechTitles.TryGetValue(partOfSpeech.Trim(), out title) ? title : partOfSpeech;
        }
    }
}
