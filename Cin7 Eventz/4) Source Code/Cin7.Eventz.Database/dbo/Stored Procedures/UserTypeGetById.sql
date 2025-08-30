-- =============================================
-- Author:			Samyuktha.V
-- Create date:		09/30/2024
-- Execute:			Tharinda Kaushalya
-- Execute date:	10/07/2024
-- Description:		Retrieves details of a user type from the UserTypes table based on the provided Id. It returns the Id, Name, and audit information
-- =============================================
CREATE PROCEDURE [dbo].[UserTypeGetById]
	@Id INT
AS
BEGIN
    SELECT	Id, Name, DateCreated, UserCreated, DateModified, UserModified
    FROM	UserTypes
    WHERE	Id = @Id
	        AND IsDeleted = 0;
END;
