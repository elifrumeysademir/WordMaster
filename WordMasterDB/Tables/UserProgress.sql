CREATE TABLE dbo.UserProgress
(
    ProgressID INT PRIMARY KEY IDENTITY(1,1),
    UserID INT NOT NULL CONSTRAINT FK_UserProgress_Users FOREIGN KEY REFERENCES dbo.Users(UserID),
    WordID INT NOT NULL CONSTRAINT FK_UserProgress_Words FOREIGN KEY REFERENCES dbo.Words(WordID) ON DELETE CASCADE,
    RepetitionCount INT DEFAULT 0,
    EaseFactor FLOAT DEFAULT 2.5,      -- SM-2 başlangıç ease factor
    Interval INT DEFAULT 1,            -- Gün cinsinden
    NextReviewDate DATETIME DEFAULT GETDATE(),
    CorrectCount INT DEFAULT 0,
    WrongCount INT DEFAULT 0,
    LastQuality INT NULL,              -- Son cevap kalitesi (0-5 arası, SM-2 için)
    IsFavorite BIT NOT NULL CONSTRAINT DF_UserProgress_IsFavorite DEFAULT 0
);
GO

CREATE UNIQUE INDEX UX_UserProgress_User_Word ON dbo.UserProgress (UserID, WordID);
GO
