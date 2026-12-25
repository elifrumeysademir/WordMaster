namespace WordMaster.Interface
{
    /// <summary>
    /// Kullanıcı işlemleri için servis arayüzü
    /// </summary>
    public interface IUserService
    {
        /// <summary>
        /// Yeni kullanıcı kaydı yapar. Başarılıysa "OK", değilse hata mesajı döner.
        /// </summary>
        string RegisterUser(string username, string password, string email);

        /// <summary>
        /// Giriş yapar. Başarılıysa UserID, bilgiler yanlışsa -1 döner.
        /// </summary>
        int LoginUser(string username, string password);

        /// <summary>
        /// Kullanıcının hedef, puan, seviye ve seri bilgilerini oturuma yükler
        /// </summary>
        void LoadUserGoals(int userId);

        /// <summary>
        /// Mevcut şifreyi doğrulayıp yenisini kaydeder. Başarılıysa "OK", değilse hata mesajı döner.
        /// </summary>
        string ChangePassword(int userId, string currentPassword, string newPassword);
    }
}
