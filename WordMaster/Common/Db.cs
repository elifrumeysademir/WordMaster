using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace WordMaster.Common
{
    /// <summary>
    /// Parametreli SQL çalıştırmak için generic yardımcı metotlar.
    /// Satırdan nesneye dönüşüm (map) çağırana bırakılır; böylece aynı kod her model tipiyle çalışır.
    /// </summary>
    public static class Db
    {
        /// <summary>
        /// Sorgunun her satırını map fonksiyonuyla T tipine çevirip liste döndürür
        /// </summary>
        public static List<T> Query<T>(string sql, Func<IDataRecord, T> map, params SqlParameter[] parameters)
        {
            if (map == null) throw new ArgumentNullException("map");
            List<T> list = new List<T>();
            using (SqlConnection conn = SConnection.GetConnection())
            using (SqlCommand cmd = CreateCommand(sql, conn, null, parameters))
            {
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read()) list.Add(map(reader));
                }
            }
            return list;
        }

        /// <summary>
        /// İlk satırı döndürür; satır yoksa T tipinin varsayılan değerini (null) döndürür
        /// </summary>
        public static T QuerySingle<T>(string sql, Func<IDataRecord, T> map, params SqlParameter[] parameters)
        {
            List<T> list = Query(sql, map, parameters);
            return list.Count > 0 ? list[0] : default(T);
        }

        /// <summary>
        /// Tek değer döndüren sorgu (COUNT, SCOPE_IDENTITY vb.)
        /// </summary>
        public static T Scalar<T>(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = SConnection.GetConnection())
            using (SqlCommand cmd = CreateCommand(sql, conn, null, parameters))
            {
                conn.Open();
                return ConvertValue<T>(cmd.ExecuteScalar());
            }
        }

        /// <summary>
        /// INSERT/UPDATE/DELETE çalıştırır, etkilenen satır sayısını döndürür
        /// </summary>
        public static int Execute(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = SConnection.GetConnection())
            using (SqlCommand cmd = CreateCommand(sql, conn, null, parameters))
            {
                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// Birden fazla komutu tek transaction içinde çalıştırır; hata olursa hepsi geri alınır
        /// </summary>
        public static TResult InTransaction<TResult>(Func<SqlConnection, SqlTransaction, TResult> work)
        {
            using (SqlConnection conn = SConnection.GetConnection())
            {
                conn.Open();
                using (SqlTransaction tx = conn.BeginTransaction())
                {
                    try
                    {
                        TResult result = work(conn, tx);
                        tx.Commit();
                        return result;
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        public static SqlCommand CreateCommand(string sql, SqlConnection conn, SqlTransaction tx, params SqlParameter[] parameters)
        {
            SqlCommand cmd = new SqlCommand(sql, conn, tx);
            if (parameters != null) cmd.Parameters.AddRange(parameters);
            return cmd;
        }

        /// <summary>
        /// null değerleri veritabanına DBNull olarak gönderen parametre oluşturur
        /// </summary>
        public static SqlParameter P(string name, object value)
        {
            return new SqlParameter(name, value ?? DBNull.Value);
        }

        /// <summary>
        /// Kolon değerini T tipinde okur; DBNull ise T'nin varsayılan değerini döndürür
        /// </summary>
        public static T Get<T>(this IDataRecord record, string column)
        {
            return ConvertValue<T>(record[column]);
        }

        public static T ConvertValue<T>(object value)
        {
            if (value == null || value == DBNull.Value) return default(T);
            Type target = Nullable.GetUnderlyingType(typeof(T)) ?? typeof(T);
            if (target.IsInstanceOfType(value)) return (T)value;
            return (T)Convert.ChangeType(value, target);
        }
    }
}
