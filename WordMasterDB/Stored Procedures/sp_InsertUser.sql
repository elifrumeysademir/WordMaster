CREATE PROCEDURE dbo.sp_InsertUser
    @Username NVARCHAR(50),
    @PasswordHash NVARCHAR(256),
    @Email NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    
    INSERT INTO dbo.Users (Username, PasswordHash, Email)
    VALUES (@Username, @PasswordHash, @Email);
    
    SELECT SCOPE_IDENTITY() AS UserID;  -- Yeni oluşturulan UserID'yi döndür
END
GO