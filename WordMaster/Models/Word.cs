using System.Collections.Generic;
using System.ComponentModel;

namespace WordMaster.Models
{
    /// <summary>
    /// CEFR dil seviyeleri
    /// </summary>
    public enum CefrLevel
    {
        A1,
        A2,
        B1,
        B2,
        C1,
        C2
    }

    /// <summary>
    /// Bir kelimeyi temsil eden model sınıfı.
    /// Metin alanları kapsüllenmiştir (boşlukları kırpar) ve IDataErrorInfo ile doğrulanır;
    /// GridControl hatalı satırı kendiliğinden işaretler.
    /// </summary>
    public class Word : IDataErrorInfo
    {
        // Veritabanı sütun uzunlukları
        public const int EnglishMaxLength = 50;
        public const int TurkishMaxLength = 100;
        public const int DefinitionMaxLength = 500;
        public const int ExampleMaxLength = 500;
        public const int PronunciationMaxLength = 100;
        public const int PartOfSpeechMaxLength = 20;

        private string _englishWord = string.Empty;
        private string _turkishMeaning = string.Empty;
        private string _definition = string.Empty;
        private string _exampleSentence = string.Empty;
        private string _pronunciation = string.Empty;
        private string _partOfSpeech = string.Empty;

        public int WordID { get; set; }

        public string EnglishWord
        {
            get { return _englishWord; }
            set { _englishWord = Clean(value); }
        }

        public string TurkishMeaning
        {
            get { return _turkishMeaning; }
            set { _turkishMeaning = Clean(value); }
        }

        public string Definition
        {
            get { return _definition; }
            set { _definition = Clean(value); }
        }

        public string ExampleSentence
        {
            get { return _exampleSentence; }
            set { _exampleSentence = Clean(value); }
        }

        public string Pronunciation
        {
            get { return _pronunciation; }
            set { _pronunciation = Clean(value); }
        }

        public string PartOfSpeech
        {
            get { return _partOfSpeech; }
            set { _partOfSpeech = Clean(value); }
        }

        public int? CategoryID { get; set; }

        /// <summary>
        /// Listelerde göstermek için (veritabanında JOIN ile gelir, kaydedilmez)
        /// </summary>
        public string CategoryName { get; set; }

        public CefrLevel CefrLevel { get; set; } = CefrLevel.A1;

        /// <summary>
        /// Kullanıcının kendi eklediği kelime mi?
        /// </summary>
        public bool IsCustom { get; set; }

        /// <summary>
        /// Kelimeyi ekleyen kullanıcı. null ise ortak (herkese açık) kelimedir.
        /// </summary>
        public int? CreatedByUserID { get; set; }

        // ---- Doğrulama ----

        /// <summary>
        /// Tüm hataları liste olarak döndürür (boşsa kelime geçerlidir)
        /// </summary>
        public List<string> Validate()
        {
            List<string> errors = new List<string>();
            AddIfNotNull(errors, this["EnglishWord"]);
            AddIfNotNull(errors, this["TurkishMeaning"]);
            AddIfNotNull(errors, this["Definition"]);
            AddIfNotNull(errors, this["ExampleSentence"]);
            AddIfNotNull(errors, this["Pronunciation"]);
            AddIfNotNull(errors, this["PartOfSpeech"]);
            return errors;
        }

        public bool IsValid
        {
            get { return Validate().Count == 0; }
        }

        // IDataErrorInfo: satırın genel hatası
        public string Error
        {
            get
            {
                List<string> errors = Validate();
                return errors.Count == 0 ? null : errors[0];
            }
        }

        // IDataErrorInfo: alan bazlı hata
        public string this[string columnName]
        {
            get
            {
                switch (columnName)
                {
                    case "EnglishWord":
                        return CheckRequired(EnglishWord, "İngilizce kelime", EnglishMaxLength);
                    case "TurkishMeaning":
                        return CheckRequired(TurkishMeaning, "Türkçe anlam", TurkishMaxLength);
                    case "Definition":
                        return CheckMaxLength(Definition, "Tanım", DefinitionMaxLength);
                    case "ExampleSentence":
                        return CheckMaxLength(ExampleSentence, "Örnek cümle", ExampleMaxLength);
                    case "Pronunciation":
                        return CheckMaxLength(Pronunciation, "Okunuş", PronunciationMaxLength);
                    case "PartOfSpeech":
                        return CheckMaxLength(PartOfSpeech, "Kelime türü", PartOfSpeechMaxLength);
                    default:
                        return null;
                }
            }
        }

        private static string Clean(string value)
        {
            return value == null ? string.Empty : value.Trim();
        }

        private static string CheckRequired(string value, string fieldName, int maxLength)
        {
            if (string.IsNullOrWhiteSpace(value))
                return fieldName + " boş bırakılamaz.";
            return CheckMaxLength(value, fieldName, maxLength);
        }

        private static string CheckMaxLength(string value, string fieldName, int maxLength)
        {
            if (value != null && value.Length > maxLength)
                return fieldName + " en fazla " + maxLength + " karakter olabilir.";
            return null;
        }

        private static void AddIfNotNull(List<string> list, string message)
        {
            if (message != null) list.Add(message);
        }
    }
}
