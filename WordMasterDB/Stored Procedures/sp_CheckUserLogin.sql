CREATE PROCEDURE dbo.sp_CheckUserLogin
    @Username NVARCHAR(50),
    @PasswordHash NVARCHAR(256)
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT UserID, Username 
    FROM dbo.Users 
    WHERE Username = @Username AND PasswordHash = @PasswordHash;
END
GO