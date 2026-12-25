using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using WordMaster.Common;
using WordMaster.Interface;

namespace WordMaster.Repository
{
    /// <summary>
    /// IRepository için generic soyut temel sınıf.
    /// Listeleme, tek kayıt getirme, sayma ve silme her tablo için aynı şekilde burada yapılır;
    /// alt sınıflar yalnızca tablo bilgisini, satır dönüşümünü ve ekleme/güncelleme sorgularını verir.
    /// </summary>
    public abstract class RepositoryBase<TEntity, TKey> : IRepository<TEntity, TKey> where TEntity : class
    {
        /// <summary>Tablo adı (ör. dbo.Categories)</summary>
        protected abstract string TableName { get; }

        /// <summary>Birincil anahtar kolonu</summary>
        protected abstract string KeyColumn { get; }

        /// <summary>
        /// Listeleme sorgusu. Varsayılan tüm kolonlar; alt sınıf JOIN gerekiyorsa değiştirir.
        /// Sorgunun kök tablosu "t" takma adını kullanmalıdır.
        /// </summary>
        protected virtual string SelectSql
        {
            get { return "SELECT t.* FROM " + TableName + " t"; }
        }

        protected virtual string OrderBy
        {
            get { return "t." + KeyColumn; }
        }

        /// <summary>Veritabanı satırını modele çevirir</summary>
        protected abstract TEntity Map(IDataRecord record);

        public abstract TKey Insert(TEntity entity);

        public abstract void Update(TEntity entity);

        public virtual List<TEntity> GetAll()
        {
            return Db.Query(SelectSql + " ORDER BY " + OrderBy, Map);
        }

        public virtual TEntity GetById(TKey id)
        {
            return Db.QuerySingle(SelectSql + " WHERE t." + KeyColumn + " = @Id", Map, Db.P("@Id", id));
        }

        public virtual void Delete(TKey id)
        {
            Db.Execute("DELETE FROM " + TableName + " WHERE " + KeyColumn + " = @Id", Db.P("@Id", id));
        }

        public virtual int Count()
        {
            return Db.Scalar<int>("SELECT COUNT(*) FROM " + TableName);
        }

        /// <summary>Koşullu listeleme (alt sınıflar için)</summary>
        protected List<TEntity> Where(string condition, params SqlParameter[] parameters)
        {
            return Db.Query(SelectSql + " WHERE " + condition + " ORDER BY " + OrderBy, Map, parameters);
        }
    }
}
