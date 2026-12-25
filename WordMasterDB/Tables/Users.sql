CREATE TABLE dbo.Users
(
    UserID INT PRIMARY KEY IDENTITY(1,1),
    Username NVARCHAR(50) UNIQUE NOT NULL,
    PasswordHash NVARCHAR(256) NOT NULL,  -- PBKDF2 (SHA256, 100.000 tekrar, tuzlu)
    Email NVARCHAR(100) UNIQUE NOT NULL,
    RegistrationDate DATETIME DEFAULT GETDATE(),
    LastLoginDate DATETIME NULL,
    Role NVARCHAR(20) NOT NULL CONSTRAINT DF_Users_Role DEFAULT 'User'
        CONSTRAINT CK_Users_Role CHECK (Role IN ('User', 'Admin'))
);
GO
