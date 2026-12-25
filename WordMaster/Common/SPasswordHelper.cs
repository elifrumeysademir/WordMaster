using System;
using System.Security.Cryptography;
using System.Text;

namespace WordMaster.Common
{
    /// <summary>
    /// Şifreleri tuzlu PBKDF2 (SHA256) ile saklar.
    /// Kayıt biçimi: PBKDF2$yineleme$tuz$özet (Base64).
    /// Eski sürümden kalan tuzsuz SHA256 kayıtları da doğrulanır ve girişte yeni biçime çevrilir.
    /// </summary>
    public static class SPasswordHelper
    {
        private const string Prefix = "PBKDF2";
        private const int Iterations = 100000;
        private const int SaltSize = 16;
        private const int HashSize = 32;

        public static string HashPassword(string password)
        {
            if (password == null) throw new ArgumentNullException("password");

            byte[] salt = new byte[SaltSize];
            using (RandomNumberGenerator rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }
            byte[] hash = Derive(password, salt, Iterations);
            return string.Format("{0}${1}${2}${3}", Prefix, Iterations, Convert.ToBase64String(salt), Convert.ToBase64String(hash));
        }

        public static bool VerifyPassword(string password, string storedHash)
        {
            if (password == null || string.IsNullOrEmpty(storedHash)) return false;

            if (IsLegacyHash(storedHash))
                return string.Equals(LegacySha256(password), storedHash, StringComparison.OrdinalIgnoreCase);

            string[] parts = storedHash.Split('$');
            int iterations;
            if (parts.Length != 4 || parts[0] != Prefix || !int.TryParse(parts[1], out iterations)) return false;

            byte[] salt = Convert.FromBase64String(parts[2]);
            byte[] expected = Convert.FromBase64String(parts[3]);
            byte[] actual = Derive(password, salt, iterations);
            return FixedTimeEquals(expected, actual);
        }

        /// <summary>
        /// Kayıt eski (tuzsuz SHA256) biçimde mi? Öyleyse girişte yenilenmelidir.
        /// </summary>
        public static bool NeedsUpgrade(string storedHash)
        {
            return IsLegacyHash(storedHash);
        }

        private static bool IsLegacyHash(string storedHash)
        {
            return storedHash != null && storedHash.Length == 64 && !storedHash.StartsWith(Prefix, StringComparison.Ordinal);
        }

        private static byte[] Derive(string password, byte[] salt, int iterations)
        {
            using (Rfc2898DeriveBytes pbkdf2 = new Rfc2898DeriveBytes(password, salt, iterations, HashAlgorithmName.SHA256))
            {
                return pbkdf2.GetBytes(HashSize);
            }
        }

        private static string LegacySha256(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new StringBuilder();
                foreach (byte b in bytes) builder.Append(b.ToString("x2"));
                return builder.ToString();
            }
        }

        private static bool FixedTimeEquals(byte[] a, byte[] b)
        {
            if (a.Length != b.Length) return false;
            int diff = 0;
            for (int i = 0; i < a.Length; i++) diff |= a[i] ^ b[i];
            return diff == 0;
        }
    }
}
