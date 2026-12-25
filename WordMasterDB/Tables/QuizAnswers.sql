CREATE TABLE dbo.QuizAnswers
(
    AnswerID INT PRIMARY KEY IDENTITY(1,1),
    SessionID INT NOT NULL CONSTRAINT FK_QuizAnswers_Sessions FOREIGN KEY REFERENCES dbo.QuizSessions(SessionID) ON DELETE CASCADE,
    WordID INT NOT NULL CONSTRAINT FK_QuizAnswers_Words FOREIGN KEY REFERENCES dbo.Words(WordID) ON DELETE CASCADE,
    QuestionType NVARCHAR(20) NOT NULL CONSTRAINT CK_QuizAnswers_Type CHECK (QuestionType IN ('MultipleChoice', 'Typing', 'Voice')),
    UserAnswer NVARCHAR(200) NULL,
    IsCorrect BIT NOT NULL,
    IsRetry BIT NOT NULL CONSTRAINT DF_QuizAnswers_IsRetry DEFAULT 0,  -- Tekrar turunda mı soruldu
    AnsweredAt DATETIME NOT NULL CONSTRAINT DF_QuizAnswers_AnsweredAt DEFAULT GETDATE()
);
GO
