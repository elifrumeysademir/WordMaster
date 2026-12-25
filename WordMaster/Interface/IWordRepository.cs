using System.Collections.Generic;
using WordMaster.Models;

namespace WordMaster.Interface
{
    /// <summary>
    /// Words tablosu: generic CRUD sözleşmesine (IRepository) kelimeye özel sorgular eklenir
    /// </summary>
    public interface IWordRepository : IRepository<Word, int>
    {
        /// <summary>
        /// Kelimeleri kullanıcının ilerleme bilgisiyle birlikte getirir
        /// </summary>
        List<WordListItem> GetWordList(int userId);

        List<Category> GetCategories();

        bool IsAdmin(int userId);
    }
}
