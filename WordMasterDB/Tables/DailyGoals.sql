CREATE TABLE dbo.DailyGoals
(
    GoalID INT PRIMARY KEY IDENTITY(1,1),
    UserID INT NOT NULL CONSTRAINT FK_DailyGoals_Users FOREIGN KEY REFERENCES dbo.Users(UserID),
    DailyWordCount INT DEFAULT 10,
    CurrentStreak INT DEFAULT 0,
    UserLevel INT DEFAULT 1,           -- Puandan hesaplanır: 1 + TotalPoints / 100
    TotalPoints INT DEFAULT 0,
    LastStudyDate DATE NULL,
    TargetLevel NVARCHAR(2) NOT NULL CONSTRAINT DF_DailyGoals_TargetLevel DEFAULT 'A1',  -- Çalışılan dil seviyesi
    OnboardingCompleted BIT NOT NULL CONSTRAINT DF_DailyGoals_Onboarding DEFAULT 0,      -- İlk açılış adımları bitti mi
    CONSTRAINT CK_DailyGoals_TargetLevel CHECK (TargetLevel IN ('A1', 'A2', 'B1', 'B2', 'C1', 'C2'))
);
GO

CREATE UNIQUE INDEX UX_DailyGoals_UserID ON dbo.DailyGoals (UserID);
GO
