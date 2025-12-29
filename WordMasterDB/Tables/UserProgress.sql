CREATE TABLE dbo.UserProgress
(
    ProgressID INT PRIMARY KEY IDENTITY(1,1),
    UserID INT NOT NULL CONSTRAINT FK_UserProgress_Users FOREIGN KEY REFERENCES dbo.Users(UserID),
    WordID INT NOT NULL CONSTRAINT FK_UserProgress_Words FOREIGN KEY REFERENCES dbo.Words(WordID),
    RepetitionCount INT DEFAULT 0,
    EaseFactor FLOAT DEFAULT 2.5,      -- SM-2 başlangıç ease factor
    Interval INT DEFAULT 1,            -- Gün cinsinden
    NextReviewDate DATETIME DEFAULT GETDATE(),
    CorrectCount INT DEFAULT 0,
    WrongCount INT DEFAULT 0,
    LastQuality INT NULL               -- Son cevap kalitesi (0-5 arası, SM-2 için)
);
GO