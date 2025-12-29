CREATE PROCEDURE dbo.sp_InsertOrUpdateDailyGoals
    @UserID INT,
    @DailyWordCount INT = NULL,
    @CurrentStreak INT = NULL,
    @UserLevel INT = NULL,
    @TotalPoints INT = NULL,
    @LastStudyDate DATE = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    IF EXISTS (SELECT 1 FROM dbo.DailyGoals WHERE UserID = @UserID)
    BEGIN
        UPDATE dbo.DailyGoals
        SET DailyWordCount = ISNULL(@DailyWordCount, DailyWordCount),
            CurrentStreak = ISNULL(@CurrentStreak, CurrentStreak),
            UserLevel = ISNULL(@UserLevel, UserLevel),
            TotalPoints = ISNULL(@TotalPoints, TotalPoints),
            LastStudyDate = ISNULL(@LastStudyDate, LastStudyDate)
        WHERE UserID = @UserID;
    END
    ELSE
    BEGIN
        INSERT INTO dbo.DailyGoals (UserID, DailyWordCount, CurrentStreak, UserLevel, TotalPoints, LastStudyDate)
        VALUES (@UserID, ISNULL(@DailyWordCount, 10), ISNULL(@CurrentStreak, 0), ISNULL(@UserLevel, 1), ISNULL(@TotalPoints, 0), @LastStudyDate);
    END
END
GO