namespace WordMaster.Interface
{
    /// <summary>
    /// Kullanıcı ayarları için servis arayüzü
    /// </summary>
    public interface ISettingsService
    {
        /// <summary>
        /// Günlük kelime hedefini günceller
        /// </summary>
        /// <param name="userId">Kullanıcı ID</param>
        /// <param name="newDailyCount">Yeni günlük hedef</param>
        /// <returns>Başarı mesajı</returns>
        string UpdateDailyWordCount(int userId, int newDailyCount);
    }
}