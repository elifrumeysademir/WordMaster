using System.Collections.Generic;
using WordMaster.Models;

namespace WordMaster.Interface
{
    /// <summary>
    /// Dil seviyesi ilerlemesi ve rozetler
    /// </summary>
    public interface IProgressService
    {
        /// <summary>
        /// Her dil seviyesi (A1, A2...) için toplam ve öğrenilen kelime sayıları
        /// </summary>
        List<LevelProgress> GetLevelProgress(int userId);

        /// <summary>
        /// Kullanıcının çalışacağı dil seviyesini değiştirir
        /// </summary>
        void SetTargetLevel(int userId, CefrLevel level);

        /// <summary>
        /// İlk açılışta seçilen günlük hedefi ve başlangıç seviyesini kaydeder
        /// </summary>
        void CompleteOnboarding(int userId, int dailyWordCount, CefrLevel level);

        /// <summary>
        /// Tüm rozetler; kazanılanların kazanma tarihi doludur
        /// </summary>
        List<Badge> GetBadges(int userId);
    }
}
