using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WordMaster.Interface
{
    /// <summary>
    /// Kullanıcı işlemleri için servis arayüzü
    /// </summary>
    public interface IUserService
    {
        /// <summary>
        /// Yeni kullanıcı kaydı yapar
        /// </summary>
        /// <param name="username">Kullanıcı adı</param>
        /// <param name="password">Şifre (düz metin)</param>
        /// <param name="email">E-posta adresi</param>
        /// <returns>Başarı mesajı veya hata</returns>
        string RegisterUser(string username, string password, string email);

        /// <summary>
        /// Kullanıcı girişini kontrol eder
        /// </summary>
        /// <param name="username">Kullanıcı adı</param>
        /// <param name="password">Şifre (düz metin)</param>
        /// <returns>Başarılıysa UserID, başarısızsa -1</returns>
        int LoginUser(string username, string password);

        /// <summary>
        /// Kullanıcının günlük hedeflerini yükler
        /// </summary>
        /// <param name="userId">Kullanıcı ID</param>
        /// <returns>Başarı mesajı</returns>
        string LoadUserGoals(int userId);

        /// <summary>
        /// Kullanıcı istatistiklerini (Streak ve Level) günceller
        /// </summary>
        /// <param name="userId">Kullanıcı ID</param>
        /// <param name="scoreToAdd">Eklenecek puan</param>
        /// <param name="isQuizCompleted">Quiz tamamlandı mı?</param>
        void UpdateUserStats(int userId, int scoreToAdd, bool isQuizCompleted);
    }
}
