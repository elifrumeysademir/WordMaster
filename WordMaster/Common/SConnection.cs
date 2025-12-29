using System;
using System.Configuration;
using System.Data.SqlClient;

namespace WordMaster.Common
{
    /// <summary>
    /// Veritabanı bağlantısını sağlayan yardımcı sınıf
    /// </summary>
    public static class SConnection
    {
        private static string _connectionString;

        /// <summary>
        /// App.config'ten connection string'i okur
        /// </summary>
        public static string ConnectionString
        {
            get
            {
                if (string.IsNullOrEmpty(_connectionString))
                {
                    _connectionString = ConfigurationManager.ConnectionStrings["WordMasterDB"].ConnectionString;
                }
                return _connectionString;
            }
        }

        /// <summary>
        /// Yeni bir SqlConnection nesnesi oluşturur
        /// </summary>
        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }
    }
}