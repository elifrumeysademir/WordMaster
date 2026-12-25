CREATE PROCEDURE dbo.sp_GetDailyWords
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
