CREATE PROCEDURE dbo.sp_UpdateProgress
    @UserID INT,
    @WordID INT,
    @Quality INT,  -- 0-5 arası (SM-2 kalite skoru)
    @NewRepetitionCount INT,
    @NewEaseFactor FLOAT,
    @NewInterval INT,
    @NewNextReviewDate DATETIME
AS
BEGIN
    SET NOCOUNT ON;
    
    UPDATE dbo.UserProgress
    SET RepetitionCount = @NewRepetitionCount,
        EaseFactor = @NewEaseFactor,
        Interval = @NewInterval,
        NextReviewDate = @NewNextReviewDate,
        LastQuality = @Quality,
        CorrectCount = CorrectCount + CASE WHEN @Quality >= 3 THEN 1 ELSE 0 END,
        WrongCount = WrongCount + CASE WHEN @Quality < 3 THEN 1 ELSE 0 END
    WHERE UserID = @UserID AND WordID = @WordID;
END
GO