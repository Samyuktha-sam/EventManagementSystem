-- =============================================
-- Author:			Tharinda Kaushalya
-- Create date:		09/30/2024
-- Execute:			Tharinda Kaushalya
-- Execute date:	10/07/2024
-- Description:		Retrieves all user records from the Users table.
-- =============================================
CREATE PROCEDURE [dbo].[UserGetAll]
AS
BEGIN
    SELECT		Id, FirstName, LastName, Email, '' AS Password, GroupId, DateCreated, UserCreated, DateModified, UserModified
    FROM		Users
	WHERE       IsDeleted = 0
    ORDER BY	LastName, FirstName;
END;
