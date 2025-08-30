CREATE PROCEDURE [dbo].[UserResetPassword]
    @Email VARCHAR(100),
    @CurrentPassword VARCHAR(50),
    @NewPassword VARCHAR(50)
AS
BEGIN
    DECLARE @UserId INT;

    SELECT @UserId = Id
    FROM Users
    WHERE Email = @Email
      AND Password = @CurrentPassword
      AND IsDeleted = 0;

    IF @UserId IS NOT NULL
    BEGIN
        UPDATE Users
        SET Password = @NewPassword,
            DateModified = GETDATE(), 
            UserModified = @UserId   
        WHERE Id = @UserId;
        SELECT 'Password updated successfully' AS Message;
    END
    ELSE
    BEGIN
        SELECT 'Invalid email or password' AS Message;
    END
END;
