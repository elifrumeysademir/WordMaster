using System;

namespace WordMaster.Common
{
    /// <summary>
    /// Puandan oyun seviyesini hesaplar. Her seviye için sabit puan gerekir.
    /// Veritabanındaki hesapla aynıdır: UserLevel = 1 + TotalPoints / 100
    /// </summary>
    public static class LevelCalculator
    {
        public const int PointsPerLevel = 100;
        public const int PointsPerCorrectAnswer = 10;

        public static int GetLevel(int totalPoints)
        {
            return 1 + Math.Max(0, totalPoints) / PointsPerLevel;
        }

        /// <summary>
        /// Mevcut seviyede toplanan puan (0..PointsPerLevel-1)
        /// </summary>
        public static int GetPointsInLevel(int totalPoints)
        {
            return Math.Max(0, totalPoints) % PointsPerLevel;
        }
    }
}
