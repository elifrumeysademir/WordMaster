-- =====================================================================
-- 02_Veritabani_Guncelle.sql
-- Mevcut WordMasterDB veritabanını yeni şemaya taşır.
-- Tekrar çalıştırılabilir (zaten yapılmış adımları atlar). Veri kaybı olmaz;
-- yalnızca birebir aynı (İngilizce + Türkçe) kelime kopyaları birleştirilir.
-- =====================================================================
USE WordMasterDB;
GO

-- 1) Kullanıcı rolü ------------------------------------------------------
IF COL_LENGTH('dbo.Users', 'Role') IS NULL
    ALTER TABLE dbo.Users ADD Role NVARCHAR(20) NOT NULL CONSTRAINT DF_Users_Role DEFAULT 'User';
GO
IF OBJECT_ID(N'dbo.CK_Users_Role', N'C') IS NULL
    ALTER TABLE dbo.Users ADD CONSTRAINT CK_Users_Role CHECK (Role IN ('User', 'Admin'));
GO
UPDATE dbo.Users SET Role = 'Admin' WHERE Username = 'elif' AND Role <> 'Admin';
GO

-- 2) Kategoriler ---------------------------------------------------------
IF OBJECT_ID(N'dbo.Categories', N'U') IS NULL
    CREATE TABLE dbo.Categories
    (
        CategoryID INT PRIMARY KEY IDENTITY(1,1),
        Name NVARCHAR(50) NOT NULL CONSTRAINT UQ_Categories_Name UNIQUE,
        Description NVARCHAR(200) NULL
    );
GO
INSERT INTO dbo.Categories (Name, Description)
SELECT v.Name, v.Description
FROM (VALUES
    (N'Genel',        N'Kategorisi belirlenmemiş kelimeler'),
    (N'Günlük Yaşam', N'Evde, sokakta ve gündelik konuşmada kullanılan kelimeler'),
    (N'Seyahat',      N'Ulaşım, otel, havalimanı ve gezi kelimeleri'),
    (N'İş Hayatı',    N'Ofis, toplantı ve kariyer kelimeleri'),
    (N'Teknoloji',    N'Bilgisayar, internet ve yazılım kelimeleri'),
    (N'Eğitim',       N'Okul, ders ve akademik kelimeler'),
    (N'Yiyecek',      N'Yemek, içecek ve restoran kelimeleri'),
    (N'Sağlık',       N'Vücut, hastalık ve sağlık kelimeleri'),
    (N'Doğa',         N'Hayvanlar, bitkiler ve hava durumu'),
    (N'Duygular',     N'Duygu ve kişilik tanımlayan kelimeler')
) AS v(Name, Description)
WHERE NOT EXISTS (SELECT 1 FROM dbo.Categories c WHERE c.Name = v.Name);
GO

-- 3) Words tablosu yeni sütunlar -----------------------------------------
IF COL_LENGTH('dbo.Words', 'CategoryID') IS NULL
    ALTER TABLE dbo.Words ADD CategoryID INT NULL;
IF COL_LENGTH('dbo.Words', 'CefrLevel') IS NULL
    ALTER TABLE dbo.Words ADD CefrLevel NVARCHAR(2) NOT NULL CONSTRAINT DF_Words_CefrLevel DEFAULT 'A1';
IF COL_LENGTH('dbo.Words', 'PartOfSpeech') IS NULL
    ALTER TABLE dbo.Words ADD PartOfSpeech NVARCHAR(20) NULL;
IF COL_LENGTH('dbo.Words', 'IsCustom') IS NULL
    ALTER TABLE dbo.Words ADD IsCustom BIT NOT NULL CONSTRAINT DF_Words_IsCustom DEFAULT 0;
IF COL_LENGTH('dbo.Words', 'CreatedByUserID') IS NULL
    ALTER TABLE dbo.Words ADD CreatedByUserID INT NULL;
IF COL_LENGTH('dbo.Words', 'CreatedAt') IS NULL
    ALTER TABLE dbo.Words ADD CreatedAt DATETIME NOT NULL CONSTRAINT DF_Words_CreatedAt DEFAULT GETDATE();
GO
IF OBJECT_ID(N'dbo.FK_Words_Categories', N'F') IS NULL
    ALTER TABLE dbo.Words ADD CONSTRAINT FK_Words_Categories FOREIGN KEY (CategoryID) REFERENCES dbo.Categories(CategoryID);
IF OBJECT_ID(N'dbo.FK_Words_Users', N'F') IS NULL
    ALTER TABLE dbo.Words ADD CONSTRAINT FK_Words_Users FOREIGN KEY (CreatedByUserID) REFERENCES dbo.Users(UserID);
IF OBJECT_ID(N'dbo.CK_Words_CefrLevel', N'C') IS NULL
    ALTER TABLE dbo.Words ADD CONSTRAINT CK_Words_CefrLevel CHECK (CefrLevel IN ('A1', 'A2', 'B1', 'B2', 'C1', 'C2'));
GO
UPDATE dbo.Words
SET CategoryID = (SELECT CategoryID FROM dbo.Categories WHERE Name = N'Genel')
WHERE CategoryID IS NULL;
GO

-- 4) UserProgress.IsFavorite ----------------------------------------------
IF COL_LENGTH('dbo.UserProgress', 'IsFavorite') IS NULL
    ALTER TABLE dbo.UserProgress ADD IsFavorite BIT NOT NULL CONSTRAINT DF_UserProgress_IsFavorite DEFAULT 0;
GO

-- 5) Kopya kelimeleri birleştir, ilerlemeleri koru ------------------------
BEGIN TRY
    BEGIN TRANSACTION;

    SELECT WordID AS DupID,
           MIN(WordID) OVER (PARTITION BY EnglishWord, TurkishMeaning, CreatedByUserID) AS KeepID
    INTO #map
    FROM dbo.Words;
    DELETE FROM #map WHERE DupID = KeepID;

    UPDATE up SET WordID = m.KeepID
    FROM dbo.UserProgress up JOIN #map m ON up.WordID = m.DupID;

    DECLARE @dupWords INT = (SELECT COUNT(*) FROM #map);
    DELETE w FROM dbo.Words w JOIN #map m ON w.WordID = m.DupID;

    ;WITH x AS (
        SELECT ROW_NUMBER() OVER (PARTITION BY UserID, WordID
                                  ORDER BY RepetitionCount DESC, ProgressID) AS rn
        FROM dbo.UserProgress)
    DELETE FROM x WHERE rn > 1;

    ;WITH g AS (
        SELECT ROW_NUMBER() OVER (PARTITION BY UserID ORDER BY GoalID) AS rn
        FROM dbo.DailyGoals)
    DELETE FROM g WHERE rn > 1;

    COMMIT TRANSACTION;
    PRINT CONCAT('Birleştirilen kopya kelime sayısı: ', @dupWords);
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
GO

-- 6) Benzersizlik indeksleri ----------------------------------------------
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_Words_English_Turkish_Owner' AND object_id = OBJECT_ID('dbo.Words'))
    CREATE UNIQUE INDEX UX_Words_English_Turkish_Owner ON dbo.Words (EnglishWord, TurkishMeaning, CreatedByUserID);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_UserProgress_User_Word' AND object_id = OBJECT_ID('dbo.UserProgress'))
    CREATE UNIQUE INDEX UX_UserProgress_User_Word ON dbo.UserProgress (UserID, WordID);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_DailyGoals_UserID' AND object_id = OBJECT_ID('dbo.DailyGoals'))
    CREATE UNIQUE INDEX UX_DailyGoals_UserID ON dbo.DailyGoals (UserID);
GO

-- 7) Kelime silinince ilerleme kayıtları da silinsin ----------------------
IF EXISTS (SELECT 1 FROM sys.foreign_keys
           WHERE name = 'FK_UserProgress_Words' AND parent_object_id = OBJECT_ID('dbo.UserProgress')
             AND delete_referential_action = 0)
BEGIN
    ALTER TABLE dbo.UserProgress DROP CONSTRAINT FK_UserProgress_Words;
    ALTER TABLE dbo.UserProgress ADD CONSTRAINT FK_UserProgress_Words
        FOREIGN KEY (WordID) REFERENCES dbo.Words(WordID) ON DELETE CASCADE;
END
GO

-- 8) Quiz geçmişi, rozetler, yapay zeka sohbeti ---------------------------
IF OBJECT_ID(N'dbo.QuizSessions', N'U') IS NULL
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
IF OBJECT_ID(N'dbo.QuizAnswers', N'U') IS NULL
    CREATE TABLE dbo.QuizAnswers
    (
        AnswerID INT PRIMARY KEY IDENTITY(1,1),
        SessionID INT NOT NULL CONSTRAINT FK_QuizAnswers_Sessions FOREIGN KEY REFERENCES dbo.QuizSessions(SessionID) ON DELETE CASCADE,
        WordID INT NOT NULL CONSTRAINT FK_QuizAnswers_Words FOREIGN KEY REFERENCES dbo.Words(WordID) ON DELETE CASCADE,
        QuestionType NVARCHAR(20) NOT NULL CONSTRAINT CK_QuizAnswers_Type CHECK (QuestionType IN ('MultipleChoice', 'Typing', 'Voice')),
        UserAnswer NVARCHAR(200) NULL,
        IsCorrect BIT NOT NULL,
        IsRetry BIT NOT NULL CONSTRAINT DF_QuizAnswers_IsRetry DEFAULT 0,
        AnsweredAt DATETIME NOT NULL CONSTRAINT DF_QuizAnswers_AnsweredAt DEFAULT GETDATE()
    );
GO
IF OBJECT_ID(N'dbo.Badges', N'U') IS NULL
    CREATE TABLE dbo.Badges
    (
        BadgeID INT PRIMARY KEY IDENTITY(1,1),
        Code NVARCHAR(30) NOT NULL CONSTRAINT UQ_Badges_Code UNIQUE,
        Name NVARCHAR(50) NOT NULL,
        Description NVARCHAR(200) NULL,
        RequiredValue INT NOT NULL CONSTRAINT DF_Badges_Required DEFAULT 1
    );
GO
IF OBJECT_ID(N'dbo.UserBadges', N'U') IS NULL
    CREATE TABLE dbo.UserBadges
    (
        UserID INT NOT NULL CONSTRAINT FK_UserBadges_Users FOREIGN KEY REFERENCES dbo.Users(UserID),
        BadgeID INT NOT NULL CONSTRAINT FK_UserBadges_Badges FOREIGN KEY REFERENCES dbo.Badges(BadgeID),
        EarnedAt DATETIME NOT NULL CONSTRAINT DF_UserBadges_EarnedAt DEFAULT GETDATE(),
        CONSTRAINT PK_UserBadges PRIMARY KEY (UserID, BadgeID)
    );
GO
IF OBJECT_ID(N'dbo.AiChatHistory', N'U') IS NULL
    CREATE TABLE dbo.AiChatHistory
    (
        ChatID INT PRIMARY KEY IDENTITY(1,1),
        UserID INT NOT NULL CONSTRAINT FK_AiChatHistory_Users FOREIGN KEY REFERENCES dbo.Users(UserID),
        Role NVARCHAR(10) NOT NULL CONSTRAINT CK_AiChatHistory_Role CHECK (Role IN ('user', 'assistant')),
        Message NVARCHAR(MAX) NOT NULL,
        CreatedAt DATETIME NOT NULL CONSTRAINT DF_AiChatHistory_CreatedAt DEFAULT GETDATE()
    );
GO

INSERT INTO dbo.Badges (Code, Name, Description, RequiredValue)
SELECT v.Code, v.Name, v.Description, v.RequiredValue
FROM (VALUES
    ('FIRST_QUIZ',   N'İlk Adım',        N'İlk quizini tamamladın',            1),
    ('PERFECT_QUIZ', N'Kusursuz',        N'Bir quizi hiç yanlış yapmadan bitirdin', 1),
    ('STREAK_3',     N'3 Günlük Seri',   N'3 gün üst üste çalıştın',           3),
    ('STREAK_7',     N'Haftalık Seri',   N'7 gün üst üste çalıştın',           7),
    ('WORDS_50',     N'50 Kelime',       N'50 farklı kelime öğrendin',         50),
    ('WORDS_100',    N'100 Kelime',      N'100 farklı kelime öğrendin',        100)
) AS v(Code, Name, Description, RequiredValue)
WHERE NOT EXISTS (SELECT 1 FROM dbo.Badges b WHERE b.Code = v.Code);
GO

-- 9) Günlük kelime prosedürü: kullanıcıya özel kelimeleri de kapsar ---------
ALTER PROCEDURE dbo.sp_GetDailyWords
    @UserID INT,
    @Count INT = 10
AS
BEGIN
    SET NOCOUNT ON;

    SELECT TOP (@Count)
        w.WordID,
        w.EnglishWord,
        w.TurkishMeaning,
        w.Definition,
        w.ExampleSentence,
        w.Pronunciation,
        up.EaseFactor,
        up.Interval,
        up.RepetitionCount
    FROM dbo.Words w
    LEFT JOIN dbo.UserProgress up ON up.WordID = w.WordID AND up.UserID = @UserID
    WHERE (w.CreatedByUserID IS NULL OR w.CreatedByUserID = @UserID)   -- Ortak kelimeler + kullanıcının kendi kelimeleri
      AND (up.ProgressID IS NULL                                       -- Kullanıcının hiç görmediği kelime
           OR up.NextReviewDate <= CAST(GETDATE() AS DATE))            -- Tekrar zamanı gelen kelime
    ORDER BY CASE WHEN up.ProgressID IS NULL THEN 1 ELSE 0 END,        -- Önce tekrarlar, sonra yeniler
             up.NextReviewDate ASC,
             w.WordID ASC;
END
GO

PRINT 'Veritabanı güncellemesi tamamlandı.';
GO
