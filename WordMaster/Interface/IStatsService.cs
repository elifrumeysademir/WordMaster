using System.Collections.Generic;
using WordMaster.Models;

namespace WordMaster.Interface
{
    /// <summary>
    /// Ana sayfa ve istatistik ekranı için özet bilgiler
    /// </summary>
    public interface IStatsService
    {
        TodaySummary GetToday(int userId);

        /// <summary>
        /// Son 7 günün puanları (bugün dahil, en eski gün başta)
        /// </summary>
        List<DailyPoints> GetLastSevenDays(int userId);

        OverallStats GetOverall(int userId);

        List<HardWord> GetHardestWords(int userId, int count);
    }
}
