CREATE TABLE dbo.Words
(
    WordID INT PRIMARY KEY IDENTITY(1,1),
    EnglishWord NVARCHAR(50) NOT NULL,
    TurkishMeaning NVARCHAR(100) NOT NULL,
    Definition NVARCHAR(500) NULL,
    ExampleSentence NVARCHAR(500) NULL,
    Pronunciation NVARCHAR(100) NULL  -- IPA formatı, örneğin /wɜːd/
);
GO