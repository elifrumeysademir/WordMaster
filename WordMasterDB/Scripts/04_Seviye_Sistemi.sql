-- =====================================================================
-- 04_Seviye_Sistemi.sql
-- Dil seviyesi (A1-B2) seçimi ve puan/seviye düzeltmesi.
-- Tekrar çalıştırılabilir. Önce 02 ve 03 betikleri çalıştırılmış olmalıdır.
-- =====================================================================
USE WordMasterDB;
GO

-- 1) Kullanıcının çalıştığı dil seviyesi ---------------------------------
IF COL_LENGTH('dbo.DailyGoals', 'TargetLevel') IS NULL
    ALTER TABLE dbo.DailyGoals ADD TargetLevel NVARCHAR(2) NOT NULL CONSTRAINT DF_DailyGoals_TargetLevel DEFAULT 'A1';
GO
IF OBJECT_ID(N'dbo.CK_DailyGoals_TargetLevel', N'C') IS NULL
    ALTER TABLE dbo.DailyGoals ADD CONSTRAINT CK_DailyGoals_TargetLevel
        CHECK (TargetLevel IN ('A1', 'A2', 'B1', 'B2', 'C1', 'C2'));
GO

-- 2) Puan ve seviye düzeltmesi --------------------------------------------
-- Eski sürüm puanı hiç kaydetmiyor, her quizde seviyeyi artırıyordu.
-- Puan, geçmişteki doğru cevaplardan (doğru başına 10) yeniden hesaplanır; seviye puandan türetilir.
UPDATE g
SET TotalPoints = ISNULL(p.Correct, 0) * 10
FROM dbo.DailyGoals g
OUTER APPLY (SELECT SUM(up.CorrectCount) AS Correct FROM dbo.UserProgress up WHERE up.UserID = g.UserID) p
WHERE ISNULL(g.TotalPoints, 0) = 0;

UPDATE dbo.DailyGoals SET UserLevel = 1 + ISNULL(TotalPoints, 0) / 100;
GO

-- 3) Günlük kelimeler artık seçili seviyeden gelir -------------------------
ALTER PROCEDURE dbo.sp_GetDailyWords
    @UserID INT,
    @Count INT = 10
AS
BEGIN
    SET NOCOUNT ON;

    -- Kullanıcının çalıştığı dil seviyesi (Seviyeler ekranından seçilir)
    DECLARE @Target NVARCHAR(2) = ISNULL((SELECT TargetLevel FROM dbo.DailyGoals WHERE UserID = @UserID), 'A1');
    DECLARE @TargetRank INT = CASE @Target WHEN 'A1' THEN 1 WHEN 'A2' THEN 2 WHEN 'B1' THEN 3
                                           WHEN 'B2' THEN 4 WHEN 'C1' THEN 5 ELSE 6 END;

    SELECT TOP (@Count)
        w.WordID,
        w.EnglishWord,
        w.TurkishMeaning,
        w.Definition,
        w.ExampleSentence,
        w.Pronunciation,
        w.CefrLevel,
        w.PartOfSpeech,
        c.Name AS CategoryName,
        up.EaseFactor,
        up.Interval,
        up.RepetitionCount
    FROM dbo.Words w
    CROSS APPLY (SELECT CASE w.CefrLevel WHEN 'A1' THEN 1 WHEN 'A2' THEN 2 WHEN 'B1' THEN 3
                                         WHEN 'B2' THEN 4 WHEN 'C1' THEN 5 ELSE 6 END AS LevelRank) r
    LEFT JOIN dbo.Categories c ON c.CategoryID = w.CategoryID
    LEFT JOIN dbo.UserProgress up ON up.WordID = w.WordID AND up.UserID = @UserID
    WHERE (w.CreatedByUserID IS NULL OR w.CreatedByUserID = @UserID)
      AND (
            -- 1) Tekrar zamanı gelen kelimeler (hangi seviyeden olursa olsun)
            (up.ProgressID IS NOT NULL AND up.NextReviewDate <= CAST(GETDATE() AS DATE))
            -- 2) Hedef seviyedeki yeni kelimeler; seviye bitince bir üst seviyeden devam eder
         OR (up.ProgressID IS NULL AND r.LevelRank >= @TargetRank)
          )
    ORDER BY CASE WHEN up.ProgressID IS NULL THEN 1 ELSE 0 END,  -- önce tekrarlar
             up.NextReviewDate,
             r.LevelRank,                                       -- sonra hedef seviyeye en yakın yeni kelimeler
             NEWID();                                           -- seviye içinde rastgele
END
GO

-- 4) B2 seviyesini genişlet (diğer seviyelerle dengelemek için) --------------
DECLARE @Seed TABLE (EnglishWord NVARCHAR(50), TurkishMeaning NVARCHAR(100), CategoryName NVARCHAR(50),
                     CefrLevel NVARCHAR(2), PartOfSpeech NVARCHAR(20));
INSERT INTO @Seed (EnglishWord, TurkishMeaning, CategoryName, CefrLevel, PartOfSpeech)
VALUES
    (N'household', N'hane', N'Günlük Yaşam', 'B2', 'noun'),
    (N'appliance', N'ev aleti', N'Günlük Yaşam', 'B2', 'noun'),
    (N'chore', N'ev işi', N'Günlük Yaşam', 'B2', 'noun'),
    (N'furnished', N'eşyalı', N'Günlük Yaşam', 'B2', 'adjective'),
    (N'tenant', N'kiracı', N'Günlük Yaşam', 'B2', 'noun'),
    (N'landlord', N'ev sahibi', N'Günlük Yaşam', 'B2', 'noun'),
    (N'itinerary', N'seyahat planı', N'Seyahat', 'B2', 'noun'),
    (N'accommodation', N'konaklama', N'Seyahat', 'B2', 'noun'),
    (N'commute', N'işe gidip gelmek', N'Seyahat', 'B2', 'verb'),
    (N'layover', N'aktarma molası', N'Seyahat', 'B2', 'noun'),
    (N'scenery', N'manzara', N'Seyahat', 'B2', 'noun'),
    (N'remote', N'uzak', N'Seyahat', 'B2', 'adjective'),
    (N'revenue', N'gelir', N'İş Hayatı', 'B2', 'noun'),
    (N'investment', N'yatırım', N'İş Hayatı', 'B2', 'noun'),
    (N'stakeholder', N'paydaş', N'İş Hayatı', 'B2', 'noun'),
    (N'outsource', N'dış kaynak kullanmak', N'İş Hayatı', 'B2', 'verb'),
    (N'productivity', N'verimlilik', N'İş Hayatı', 'B2', 'noun'),
    (N'feasible', N'uygulanabilir', N'İş Hayatı', 'B2', 'adjective'),
    (N'encryption', N'şifreleme', N'Teknoloji', 'B2', 'noun'),
    (N'bandwidth', N'bant genişliği', N'Teknoloji', 'B2', 'noun'),
    (N'interface', N'arayüz', N'Teknoloji', 'B2', 'noun'),
    (N'automate', N'otomatikleştirmek', N'Teknoloji', 'B2', 'verb'),
    (N'compatible', N'uyumlu', N'Teknoloji', 'B2', 'adjective'),
    (N'innovation', N'yenilik', N'Teknoloji', 'B2', 'noun'),
    (N'assessment', N'değerlendirme', N'Eğitim', 'B2', 'noun'),
    (N'thesis', N'tez', N'Eğitim', 'B2', 'noun'),
    (N'tuition', N'öğrenim ücreti', N'Eğitim', 'B2', 'noun'),
    (N'literacy', N'okuryazarlık', N'Eğitim', 'B2', 'noun'),
    (N'comprehend', N'kavramak', N'Eğitim', 'B2', 'verb'),
    (N'evaluate', N'değerlendirmek', N'Eğitim', 'B2', 'verb'),
    (N'nutritious', N'besleyici', N'Yiyecek', 'B2', 'adjective'),
    (N'seasoning', N'baharat', N'Yiyecek', 'B2', 'noun'),
    (N'leftovers', N'artık yemek', N'Yiyecek', 'B2', 'noun'),
    (N'appetite', N'iştah', N'Yiyecek', 'B2', 'noun'),
    (N'vegetarian', N'vejetaryen', N'Yiyecek', 'B2', 'noun'),
    (N'diagnosis', N'teşhis', N'Sağlık', 'B2', 'noun'),
    (N'treatment', N'tedavi', N'Sağlık', 'B2', 'noun'),
    (N'chronic', N'kronik', N'Sağlık', 'B2', 'adjective'),
    (N'surgery', N'ameliyat', N'Sağlık', 'B2', 'noun'),
    (N'contagious', N'bulaşıcı', N'Sağlık', 'B2', 'adjective'),
    (N'well-being', N'esenlik', N'Sağlık', 'B2', 'noun'),
    (N'habitat', N'yaşam alanı', N'Doğa', 'B2', 'noun'),
    (N'endangered', N'nesli tükenmekte olan', N'Doğa', 'B2', 'adjective'),
    (N'erosion', N'erozyon', N'Doğa', 'B2', 'noun'),
    (N'renewable', N'yenilenebilir', N'Doğa', 'B2', 'adjective'),
    (N'emission', N'salım', N'Doğa', 'B2', 'noun'),
    (N'anxious', N'kaygılı', N'Duygular', 'B2', 'adjective'),
    (N'resentment', N'kırgınlık', N'Duygular', 'B2', 'noun'),
    (N'empathy', N'empati', N'Duygular', 'B2', 'noun'),
    (N'overwhelmed', N'bunalmış', N'Duygular', 'B2', 'adjective'),
    (N'relieved', N'rahatlamış', N'Duygular', 'B2', 'adjective'),
    (N'significant', N'kayda değer', N'Genel', 'B2', 'adjective'),
    (N'consequence', N'sonuç', N'Genel', 'B2', 'noun'),
    (N'approach', N'yaklaşım', N'Genel', 'B2', 'noun'),
    (N'whereas', N'oysa', N'Genel', 'B2', 'conjunction'),
    (N'nevertheless', N'yine de', N'Genel', 'B2', 'adverb'),
    (N'acknowledge', N'kabul etmek', N'Genel', 'B2', 'verb'),
    (N'emphasize', N'vurgulamak', N'Genel', 'B2', 'verb'),
    (N'reluctant', N'isteksiz', N'Genel', 'B2', 'adjective');

INSERT INTO dbo.Words (EnglishWord, TurkishMeaning, CategoryID, CefrLevel, PartOfSpeech, IsCustom, CreatedByUserID)
SELECT s.EnglishWord, s.TurkishMeaning, c.CategoryID, s.CefrLevel, s.PartOfSpeech, 0, NULL
FROM @Seed s
JOIN dbo.Categories c ON c.Name = s.CategoryName
WHERE NOT EXISTS (SELECT 1 FROM dbo.Words w
                  WHERE w.EnglishWord = s.EnglishWord AND w.TurkishMeaning = s.TurkishMeaning
                    AND w.CreatedByUserID IS NULL);
GO

DECLARE @Words NVARCHAR(200) = (
    SELECT STRING_AGG(CONCAT(CefrLevel, ': ', Cnt), '  ') WITHIN GROUP (ORDER BY CefrLevel)
    FROM (SELECT CefrLevel, COUNT(*) AS Cnt FROM dbo.Words GROUP BY CefrLevel) t);
PRINT CONCAT('Seviyelere göre kelime sayısı -> ', @Words);
PRINT 'Seviye sistemi güncellemesi tamamlandı.';
GO
