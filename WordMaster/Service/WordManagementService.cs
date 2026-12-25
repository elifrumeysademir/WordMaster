using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using WordMaster.Interface;
using WordMaster.Models;
using WordMaster.Repository;

namespace WordMaster.Service
{
    /// <summary>
    /// Kelime kütüphanesi iş kuralları.
    /// Herkes kelimeleri ve kendi ilerlemesini görür; ekleme, düzenleme ve silme yalnızca yöneticiye açıktır.
    /// Yetki her işlemde veritabanındaki role göre tekrar kontrol edilir.
    /// </summary>
    public class WordManagementService
    {
        private readonly IWordRepository _repository;
        private readonly int _userId;
        private readonly bool _isAdmin;

        public WordManagementService() : this(new WordRepository(), Common.SCurrentUser.UserID)
        {
        }

        public WordManagementService(IWordRepository repository, int userId)
        {
            if (repository == null) throw new ArgumentNullException("repository");
            _repository = repository;
            _userId = userId;
            _isAdmin = repository.IsAdmin(userId);
        }

        public bool IsAdmin
        {
            get { return _isAdmin; }
        }

        public List<WordListItem> GetWords()
        {
            return _repository.GetWordList(_userId);
        }

        public List<Category> GetCategories()
        {
            return _repository.GetCategories();
        }

        /// <summary>
        /// Yeni kelimeyi ekler veya var olanı günceller. Kural ihlalinde InvalidOperationException fırlatır.
        /// </summary>
        public void Save(Word word)
        {
            if (word == null) throw new ArgumentNullException("word");
            EnsureAdmin();

            List<string> errors = word.Validate();
            if (errors.Count > 0) throw new InvalidOperationException(errors[0]);

            try
            {
                if (word.WordID == 0)
                {
                    word.IsCustom = false;
                    word.CreatedByUserID = null; // Yöneticinin eklediği kelime herkese açıktır
                    _repository.Insert(word);
                }
                else
                {
                    _repository.Update(word);
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2601 || ex.Number == 2627)
                    throw new InvalidOperationException("Bu kelime ve anlam zaten kayıtlı.");
                throw;
            }
        }

        public void Delete(Word word)
        {
            if (word == null) throw new ArgumentNullException("word");
            EnsureAdmin();
            if (word.WordID != 0) _repository.Delete(word.WordID);
        }

        private void EnsureAdmin()
        {
            if (!_isAdmin) throw new InvalidOperationException("Kelimeleri yalnızca yönetici değiştirebilir.");
        }
    }
}
