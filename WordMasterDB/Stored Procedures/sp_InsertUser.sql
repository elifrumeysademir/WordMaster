CREATE PROCEDURE dbo.sp_InsertUser
    @Username NVARCHAR(50),
    @PasswordHash NVARCHAR(256),
    @Email NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    -- Sistemdeki ilk kullanıcı yönetici olur (yeni kurulumda kelime ve kategori yönetimi için)
    DECLARE @Role NVARCHAR(20) = CASE WHEN EXISTS (SELECT 1 FROM dbo.Users) THEN 'User' ELSE 'Admin' END;

    INSERT INTO dbo.Users (Username, PasswordHash, Email, Role)
    VALUES (@Username, @PasswordHash, @Email, @Role);

    SELECT SCOPE_IDENTITY() AS UserID;  -- Yeni oluşturulan UserID'yi döndür
END
GO
