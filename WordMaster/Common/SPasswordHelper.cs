using System;
using System.Security.Cryptography;
using System.Text;

namespace WordMaster.Common
{
    /// <summary>
    /// Şifre hashleme ve doğrulama işlemlerini yapan yardımcı sınıf
    /// </summary>
    public static class SPasswordHelper
    {
        /// <summary>
        /// Verilen şifreyi SHA256 ile hash'ler
        /// </summary>
        /// <param name="password">Düz metin şifre</param>
        /// <returns>Hashlenmiş şifre (hex string)</returns>
        public static string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }
                return builder.ToString();
            }
        }

        /// <summary>
        /// Hashlenmiş şifreyi verilen şifreyle karşılaştırır
        /// </summary>
        public static bool VerifyPassword(string password, string hashedPassword)
        {
            string hashOfInput = HashPassword(password);
            return string.Equals(hashOfInput, hashedPassword, StringComparison.OrdinalIgnoreCase);
        }
    }
}