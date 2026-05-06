CREATE OR ALTER  PROCEDURE [dbo].[PR_User_Login]  'DavidGreen','David@303'
    @UserName NVARCHAR(50),
    @Password NVARCHAR(50)
AS
BEGIN
    SELECT 
        [dbo].[MST_USER].[UserID], 
        [dbo].[MST_USER].[UserName], 
        [dbo].[MST_USER].[Mobile], 
        [dbo].[MST_USER].[Email], 
        [dbo].[MST_USER].[Password]
       
    FROM 
        [dbo].[MST_USER] 
    WHERE 
        [dbo].[MST_USER].[UserName] = @UserName 
        AND [dbo].[MST_USER].[Password] = @Password;
END