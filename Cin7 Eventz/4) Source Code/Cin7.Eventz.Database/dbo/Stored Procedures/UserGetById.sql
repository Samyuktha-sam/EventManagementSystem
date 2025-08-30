-- =============================================
-- Author:			Tharinda Kaushalya
-- Create date:		09/30/2024
-- Execute:			Tharinda Kaushalya
-- Execute date:	10/07/2024
-- Description:		Retrieves details of a specific user from the Users table based on the provided Id.
-- =============================================
CREATE PROCEDURE [dbo].[UserGetById]
    @Id INT
AS
BEGIN
    SELECT	Id, FirstName, LastName, Email, GroupId, '' AS Password, DateCreated, UserCreated, DateModified, UserModified
    FROM	Users
    WHERE	Id = @Id
	        AND IsDeleted = 0;
END;
