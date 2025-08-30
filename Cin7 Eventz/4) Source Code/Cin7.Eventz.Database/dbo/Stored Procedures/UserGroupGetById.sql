-- =============================================
-- Author:			Tharinda Kaushalya
-- Create date:		09/30/2024
-- Execute:			Tharinda Kaushalya
-- Execute date:	10/07/2024
-- Description:		Retrieves details of a specific user group from the UserGroups table based on the provided Id.
-- =============================================
CREATE PROCEDURE [dbo].[UserGroupGetById]
    @Id INT
AS
BEGIN
    SELECT	Id, Name, TypeId, DateCreated, UserCreated, DateModified, UserModified
    FROM	UserGroups
    WHERE	Id = @Id
	        AND IsDeleted = 0;
END;
