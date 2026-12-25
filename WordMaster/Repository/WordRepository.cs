using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using WordMaster.Common;
using WordMaster.Interface;
using WordMaster.Models;

namespace WordMaster.Repository
{
    /// <summary>
    /// Words tablosu. Ortak CRUD işlemleri RepositoryBase'den gelir; burada kelimeye özel sorgular vardır.
    /// Hataları yutmaz; üst katman (servis) karar verir.
    /// </summary>
    public class WordRepository : RepositoryBase<Word, int>, IWordRepository
    {
        private readonly CategoryRepository _categories = new CategoryRepository();

        protected override string TableName { get { return "dbo.Words"; } }

        protected override string KeyColumn { get { return "WordID"; } }

        protected override string SelectSql
        {
            get
            {
                return @"SELECT t.WordID, t.EnglishWord, t.TurkishMeaning, t.Definition, t.ExampleSentence, t.Pronunciation,
                                t.CategoryID, c.Name AS CategoryName, t.CefrLevel, t.PartOfSpeech, t.IsCustom, t.CreatedByUserID
                         FROM dbo.Words t LEFT JOIN dbo.Categories c ON c.CategoryID = t.CategoryID";
            }
        }

        protected override string OrderBy { get { return "t.CefrLevel, t.EnglishWord"; } }

        protected override Word Map(IDataRecord record)
        {
            return Fill(new Word(), record);
        }

        /// <summary>
        /// Ortak kolonları her Word türevine (Word, WordListItem) yazan generic dönüşüm
        /// </summary>
        private static T Fill<T>(T word, IDataRecord record) where T : Word
        {
            word.WordID = record.Get<int>("WordID");
            word.EnglishWord = record.Get<string>("EnglishWord") ?? string.Empty;
            word.TurkishMeaning = record.Get<string>("TurkishMeaning") ?? string.Empty;
            word.Definition = record.Get<string>("Definition") ?? string.Empty;
            word.ExampleSentence = record.Get<string>("ExampleSentence") ?? string.Empty;
            word.Pronunciation = record.Get<string>("Pronunciation") ?? string.Empty;
            word.CategoryID = record.Get<int?>("CategoryID");
            word.CategoryName = record.Get<string>("CategoryName") ?? string.Empty;
            word.CefrLevel = LanguageInfo.ParseLevel(record.Get<string>("CefrLevel"));
            word.PartOfSpeech = record.Get<string>("PartOfSpeech") ?? string.Empty;
            word.IsCustom = record.Get<bool>("IsCustom");
            word.CreatedByUserID = record.Get<int?>("CreatedByUserID");
            return word;
        }

        public List<WordListItem> GetWordList(int userId)
        {
            const string sql = @"
                SELECT w.WordID, w.EnglishWord, w.TurkishMeaning, w.Definition, w.ExampleSentence,
                       w.Pronunciation, w.CategoryID, c.Name AS CategoryName, w.CefrLevel,
                       w.PartOfSpeech, w.IsCustom, w.CreatedByUserID,
                       up.RepetitionCount, up.CorrectCount, up.WrongCount, up.NextReviewDate
                FROM dbo.Words w
                LEFT JOIN dbo.Categories c ON c.CategoryID = w.CategoryID
                LEFT JOIN dbo.UserProgress up ON up.WordID = w.WordID AND up.UserID = @UserID
                WHERE w.CreatedByUserID IS NULL OR w.CreatedByUserID = @UserID
                ORDER BY w.CefrLevel, w.EnglishWord, w.TurkishMeaning";

            return Db.Query(sql, record =>
            {
                WordListItem item = Fill(new WordListItem(), record);
                item.RepetitionCount = record.Get<int?>("RepetitionCount");
                item.CorrectCount = record.Get<int?>("CorrectCount") ?? 0;
                item.WrongCount = record.Get<int?>("WrongCount") ?? 0;
                item.NextReviewDate = record.Get<DateTime?>("NextReviewDate");
                return item;
            }, Db.P("@UserID", userId));
        }

        public List<Category> GetCategories()
        {
            return _categories.GetAll();
        }

        public override int Insert(Word word)
        {
            const string sql = @"
                INSERT INTO dbo.Words (EnglishWord, TurkishMeaning, Definition, ExampleSentence, Pronunciation,
                                       CategoryID, CefrLevel, PartOfSpeech, IsCustom, CreatedByUserID)
                VALUES (@English, @Turkish, @Definition, @Example, @Pronunciation,
                        @CategoryID, @Level, @PartOfSpeech, @IsCustom, @CreatedBy);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            word.WordID = Db.Scalar<int>(sql, Parameters(word));
            return word.WordID;
        }

        public override void Update(Word word)
        {
            const string sql = @"
                UPDATE dbo.Words
                SET EnglishWord = @English, TurkishMeaning = @Turkish, Definition = @Definition,
                    ExampleSentence = @Example, Pronunciation = @Pronunciation, CategoryID = @CategoryID,
                    CefrLevel = @Level, PartOfSpeech = @PartOfSpeech
                WHERE WordID = @WordID";

            List<SqlParameter> parameters = new List<SqlParameter>(Parameters(word)) { Db.P("@WordID", word.WordID) };
            Db.Execute(sql, parameters.ToArray());
        }

        public bool IsAdmin(int userId)
        {
            string role = Db.Scalar<string>("SELECT Role FROM dbo.Users WHERE UserID = @UserID", Db.P("@UserID", userId));
            return string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase);
        }

        private static SqlParameter[] Parameters(Word word)
        {
            return new[]
            {
                Db.P("@English", word.EnglishWord),
                Db.P("@Turkish", word.TurkishMeaning),
                Db.P("@Definition", NullIfEmpty(word.Definition)),
                Db.P("@Example", NullIfEmpty(word.ExampleSentence)),
                Db.P("@Pronunciation", NullIfEmpty(word.Pronunciation)),
                Db.P("@CategoryID", word.CategoryID),
                Db.P("@Level", word.CefrLevel.ToString()),
                Db.P("@PartOfSpeech", NullIfEmpty(word.PartOfSpeech)),
                Db.P("@IsCustom", word.IsCustom),
                Db.P("@CreatedBy", word.CreatedByUserID)
            };
        }

        private static string NullIfEmpty(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? null : value;
        }
    }
}
