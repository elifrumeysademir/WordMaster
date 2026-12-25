CREATE TABLE dbo.AiChatHistory
(
    ChatID INT PRIMARY KEY IDENTITY(1,1),
    UserID INT NOT NULL CONSTRAINT FK_AiChatHistory_Users FOREIGN KEY REFERENCES dbo.Users(UserID),
    Role NVARCHAR(10) NOT NULL CONSTRAINT CK_AiChatHistory_Role CHECK (Role IN ('user', 'assistant')),
    Message NVARCHAR(MAX) NOT NULL,
    CreatedAt DATETIME NOT NULL CONSTRAINT DF_AiChatHistory_CreatedAt DEFAULT GETDATE()
);
GO
