-- =====================================================================
-- 05_Ilk_Acilis.sql
-- İlk açılış adımları (günlük hedef + seviye testi) için alan ekler.
-- Tekrar çalıştırılabilir.
-- =====================================================================
USE WordMasterDB;
GO

IF COL_LENGTH('dbo.DailyGoals', 'OnboardingCompleted') IS NULL
BEGIN
    ALTER TABLE dbo.DailyGoals ADD OnboardingCompleted BIT NOT NULL CONSTRAINT DF_DailyGoals_Onboarding DEFAULT 0;
END
GO

-- Daha önce çalışmış kullanıcılar ilk açılış ekranını görmez; hiç çalışmamış olanlar görür
UPDATE g SET OnboardingCompleted = 1
FROM dbo.DailyGoals g
WHERE g.OnboardingCompleted = 0
  AND EXISTS (SELECT 1 FROM dbo.UserProgress up WHERE up.UserID = g.UserID);
GO

PRINT 'İlk açılış güncellemesi tamamlandı.';
GO
