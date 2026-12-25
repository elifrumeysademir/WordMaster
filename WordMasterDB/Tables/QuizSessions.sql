CREATE TABLE dbo.QuizSessions
(
    SessionID INT PRIMARY KEY IDENTITY(1,1),
    UserID INT NOT NULL CONSTRAINT FK_QuizSessions_Users FOREIGN KEY REFERENCES dbo.Users(UserID),
    StartedAt DATETIME NOT NULL CONSTRAINT DF_QuizSessions_StartedAt DEFAULT GETDATE(),
    CompletedAt DATETIME NULL,
    TotalQuestions INT NOT NULL CONSTRAINT DF_QuizSessions_Total DEFAULT 0,
    CorrectCount INT NOT NULL CONSTRAINT DF_QuizSessions_Correct DEFAULT 0,
    Score INT NOT NULL CONSTRAINT DF_QuizSessions_Score DEFAULT 0
);
GO
