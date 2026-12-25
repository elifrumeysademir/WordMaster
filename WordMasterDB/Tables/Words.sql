CREATE TABLE dbo.Words
(
    WordID INT PRIMARY KEY IDENTITY(1,1),
    EnglishWord NVARCHAR(50) NOT NULL,
    TurkishMeaning NVARCHAR(100) NOT NULL,
    Definition NVARCHAR(500) NULL,
    ExampleSentence NVARCHAR(500) NULL,
    Pronunciation NVARCHAR(100) NULL,  -- IPA formatı, örneğin /wɜːd/
    CategoryID INT NULL CONSTRAINT FK_Words_Categories FOREIGN KEY REFERENCES dbo.Categories(CategoryID),
    CefrLevel NVARCHAR(2) NOT NULL CONSTRAINT DF_Words_CefrLevel DEFAULT 'A1',
    PartOfSpeech NVARCHAR(20) NULL,
    IsCustom BIT NOT NULL CONSTRAINT DF_Words_IsCustom DEFAULT 0,  -- Kullanıcının kendi eklediği kelime
    CreatedByUserID INT NULL CONSTRAINT FK_Words_Users FOREIGN KEY REFERENCES dbo.Users(UserID),  -- NULL: ortak kelime
    CreatedAt DATETIME NOT NULL CONSTRAINT DF_Words_CreatedAt DEFAULT GETDATE(),
    CONSTRAINT CK_Words_CefrLevel CHECK (CefrLevel IN ('A1', 'A2', 'B1', 'B2', 'C1', 'C2'))
);
GO

CREATE UNIQUE INDEX UX_Words_English_Turkish_Owner
    ON dbo.Words (EnglishWord, TurkishMeaning, CreatedByUserID);
GO
