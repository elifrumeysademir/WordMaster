using System.Collections.Generic;

namespace WordMaster.Interface
{
    /// <summary>
    /// Her tablo için ortak CRUD sözleşmesi.
    /// TEntity: model sınıfı, TKey: birincil anahtar tipi.
    /// </summary>
    public interface IRepository<TEntity, TKey> where TEntity : class
    {
        List<TEntity> GetAll();

        /// <summary>
        /// Kayıt yoksa null döndürür
        /// </summary>
        TEntity GetById(TKey id);

        /// <summary>
        /// Yeni kaydı ekler ve oluşan anahtarı döndürür
        /// </summary>
        TKey Insert(TEntity entity);

        void Update(TEntity entity);

        void Delete(TKey id);

        int Count();
    }
}
