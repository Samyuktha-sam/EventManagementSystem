-- =============================================
-- Author:			Tharinda Kaushalya
-- Create date:		09/30/2024
-- Execute:			Tharinda Kaushalya
-- Execute date:	10/07/2024
-- Description:		Updates an existing user details corresponding to the Id if the Id is provided, or inserts a new user if the Id is not provided.
-- =============================================
CREATE PROCEDURE [dbo].[UserSave]
    @Id				INT,
    @FirstName		VARCHAR(100),
    @LastName		VARCHAR(100),
    @Email			VARCHAR(255),
    @Password		VARCHAR(255),
    @GroupId		INT,
    @UserCreated	INT,
    @DateCreated	DATETIME,
    @UserModified	INT,
    @DateModified	DATETIME
    
AS
BEGIN
    IF (@Id > 0)
    BEGIN
        UPDATE	Users
        SET		FirstName = @FirstName, LastName = @LastName, Email = @Email, Password = @Password, GroupId = @GroupId, UserModified = @UserModified, @DateModified = GETDATE()  
        WHERE	Id = @Id
		        AND IsDeleted = 0;
    END
    ELSE
    BEGIN
        INSERT INTO Users (FirstName,LastName,Email, Password, GroupId, UserCreated, DateCreated)
        VALUES (@FirstName, @LastName, @Email, @Password, @GroupId, @UserCreated, GETDATE());

        SELECT SCOPE_IDENTITY() AS NewId;
    END
END;
