CREATE TABLE dbo.DailyGoals
(
    GoalID INT PRIMARY KEY IDENTITY(1,1),
    UserID INT NOT NULL CONSTRAINT FK_DailyGoals_Users FOREIGN KEY REFERENCES dbo.Users(UserID),
    DailyWordCount INT DEFAULT 10,
    CurrentStreak INT DEFAULT 0,
    UserLevel INT DEFAULT 1,
    TotalPoints INT DEFAULT 0,
    LastStudyDate DATE NULL
);
GO