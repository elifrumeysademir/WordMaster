using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using WordMaster.Common;
using WordMaster.Interface;
using WordMaster.Models;
using WordMaster.Repository;

namespace WordMaster.Service
{
    /// <summary>
    /// Yönetici iş kuralları. Yetki her çağrıda veritabanındaki role göre tekrar kontrol edilir;
    /// yönetici kendini silemez, son yönetici rolünü kaybedemez.
    /// </summary>
    public class AdminService : IAdminService
    {
        private readonly UserRepository _users;
        private readonly IRepository<Category, int> _categories;
        private readonly IWordRepository _words;

        public AdminService() : this(new UserRepository(), new CategoryRepository(), new WordRepository())
        {
        }

        public AdminService(UserRepository users, IRepository<Category, int> categories, IWordRepository words)
        {
            if (users == null) throw new ArgumentNullException("users");
            if (categories == null) throw new ArgumentNullException("categories");
            if (words == null) throw new ArgumentNullException("words");
            _users = users;
            _categories = categories;
            _words = words;
        }

        private void RequireAdmin()
        {
            if (!_words.IsAdmin(SCurrentUser.UserID))
                throw new UnauthorizedAccessException("Bu işlem yalnızca yöneticiye açıktır.");
        }

        public List<UserAccount> GetUsers()
        {
            RequireAdmin();
            return _users.GetAll();
        }

        public string ResetPassword(int userId)
        {
            RequireAdmin();
            UserAccount user = RequireUser(userId);
            string password = GeneratePassword();
            _users.SetPasswordHash(user.UserID, SPasswordHelper.HashPassword(password));
            Log.Info("Şifre sıfırlandı: " + user.Username);
            return password;
        }

        public void SetAdmin(int userId, bool isAdmin)
        {
            RequireAdmin();
            UserAccount user = RequireUser(userId);
            if (user.IsAdmin == isAdmin) return;
            if (!isAdmin && userId == SCurrentUser.UserID)
                throw new InvalidOperationException("Kendi yönetici yetkini kaldıramazsın.");
            if (!isAdmin && _users.CountAdmins() <= 1)
                throw new InvalidOperationException("Sistemde en az bir yönetici kalmalı.");

            user.Role = isAdmin ? "Admin" : "User";
            _users.Update(user);
            Log.Info("Rol değişti: " + user.Username + " -> " + user.Role);
        }

        public void DeleteUser(int userId)
        {
            RequireAdmin();
            UserAccount user = RequireUser(userId);
            if (userId == SCurrentUser.UserID) throw new InvalidOperationException("Kendi hesabını silemezsin.");
            if (user.IsAdmin && _users.CountAdmins() <= 1) throw new InvalidOperationException("Son yönetici silinemez.");
            _users.Delete(userId);
            Log.Info("Kullanıcı silindi: " + user.Username);
        }

        public List<Category> GetCategories()
        {
            return _categories.GetAll();
        }

        public void SaveCategory(Category category)
        {
            RequireAdmin();
            if (category == null) throw new ArgumentNullException("category");
            category.Name = (category.Name ?? string.Empty).Trim();
            category.Description = string.IsNullOrWhiteSpace(category.Description) ? null : category.Description.Trim();

            if (category.Name.Length == 0) throw new ArgumentException("Kategori adı boş olamaz.");
            if (category.Name.Length > Category.NameMaxLength) throw new ArgumentException("Kategori adı en fazla " + Category.NameMaxLength + " karakter olabilir.");
            if (category.Description != null && category.Description.Length > Category.DescriptionMaxLength)
                throw new ArgumentException("Açıklama en fazla " + Category.DescriptionMaxLength + " karakter olabilir.");

            CategoryRepository repository = _categories as CategoryRepository;
            if (repository != null && repository.NameExists(category.Name, category.CategoryID))
                throw new ArgumentException("Bu isimde bir kategori zaten var.");

            if (category.CategoryID == 0) _categories.Insert(category);
            else _categories.Update(category);
        }

        public void DeleteCategory(int categoryId)
        {
            RequireAdmin();
            _categories.Delete(categoryId);
        }

        private UserAccount RequireUser(int userId)
        {
            UserAccount user = _users.GetById(userId);
            if (user == null) throw new InvalidOperationException("Kullanıcı bulunamadı.");
            return user;
        }

        /// <summary>
        /// Karıştırılabilen karakterler (0/O, 1/l) olmadan 10 karakterlik geçici şifre
        /// </summary>
        private static string GeneratePassword()
        {
            const string chars = "abcdefghjkmnpqrstuvwxyzABCDEFGHJKMNPQRSTUVWXYZ23456789";
            byte[] bytes = new byte[10];
            using (RandomNumberGenerator rng = RandomNumberGenerator.Create()) rng.GetBytes(bytes);
            StringBuilder password = new StringBuilder("Wm-");
            foreach (byte b in bytes) password.Append(chars[b % chars.Length]);
            return password.ToString();
        }
    }
}
