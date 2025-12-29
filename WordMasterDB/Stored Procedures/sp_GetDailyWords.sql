CREATE PROCEDURE dbo.sp_GetDailyWords
    @UserID INT,
    @Count INT = 10
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT TOP (@Count) 
        w.WordID, 
        w.EnglishWord, 
        w.TurkishMeaning, 
        w.Definition, 
        w.ExampleSentence, 
        w.Pronunciation,
        up.EaseFactor,
        up.Interval,
        up.RepetitionCount
    FROM dbo.UserProgress up
    INNER JOIN dbo.Words w ON up.WordID = w.WordID
    WHERE up.UserID = @UserID 
      AND up.NextReviewDate <= CAST(GETDATE() AS DATE)
    ORDER BY up.NextReviewDate ASC;
END
GO