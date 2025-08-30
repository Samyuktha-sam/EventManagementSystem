-- =============================================
-- Author:			Tharinda Kaushalya
-- Create date:		09/30/2024
-- Execute:			Tharinda Kaushalya
-- Execute date:	10/07/2024
-- Description:		Retrieves details of a specific resource from the Resources table based on the provided Id.
-- =============================================
CREATE PROCEDURE [dbo].[ResourceGetById]
    @Id INT
AS
BEGIN
    SELECT	Id, Name, ModuleId, DateCreated, UserCreated, DateModified, UserModified
    FROM	Resources
    WHERE	Id = @Id
	        AND IsDeleted = 0;
END;
