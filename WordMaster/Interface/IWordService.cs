using System;
using System.Collections.Generic;
using System.Data;

namespace WordMaster.Interface
{
    /// <summary>
    /// Kelime ve öğrenme işlemleri için servis arayüzü
    /// </summary>
    public interface IWordService
    {
        /// <summary>
        /// SRS algoritmasına göre bugün öğrenilmesi/gözden geçirilmesi gereken kelimeleri getirir
        /// </summary>
        /// <param name="userId">Kullanıcı ID</param>
        /// <param name="count">Getirilecek kelime sayısı (varsayılan günlük hedef)</param>
        /// <returns>Kelimelerin olduğu DataTable</returns>
        DataTable GetDailyWords(int userId, int count = 10);

        /// <summary>
        /// Quiz sonrası kelime progress'ini SM-2 algoritmasına göre günceller
        /// </summary>
        /// <param name="userId">Kullanıcı ID</param>
        /// <param name="wordId">Kelime ID</param>
        /// <param name="quality">Cevap kalitesi (0-5 arası)</param>
        /// <returns>Başarı mesajı</returns>
        string UpdateWordProgress(int userId, int wordId, int quality);

        /// <summary>
        /// Kullanıcının istatistiklerini getirir (öğrenilen kelime, doğruluk oranı vs.)
        /// </summary>
        /// <param name="userId">Kullanıcı ID</param>
        /// <returns>İstatistikleri içeren DataTable</returns>
        DataTable GetUserStatistics(int userId);
    }
}