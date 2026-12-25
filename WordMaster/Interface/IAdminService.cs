using System.Collections.Generic;
using WordMaster.Models;

namespace WordMaster.Interface
{
    /// <summary>
    /// Yönetici işlemleri: kullanıcılar ve kategoriler. Her işlem yetki kontrolü yapar.
    /// </summary>
    public interface IAdminService
    {
        List<UserAccount> GetUsers();

        /// <summary>Rastgele geçici şifre üretip kaydeder ve döndürür</summary>
        string ResetPassword(int userId);

        void SetAdmin(int userId, bool isAdmin);

        void DeleteUser(int userId);

        List<Category> GetCategories();

        /// <summary>CategoryID 0 ise ekler, değilse günceller</summary>
        void SaveCategory(Category category);

        void DeleteCategory(int categoryId);
    }
}
