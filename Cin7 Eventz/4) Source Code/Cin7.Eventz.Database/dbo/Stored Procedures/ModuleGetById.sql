-- =============================================
-- Author:			Pooja Malagala
-- Create date:		09/30/2024
-- Execute:			Tharinda Kaushalya
-- Execute date:	10/07/2024
-- Description:		Retrieves details of a specific module from the Modules table based on the provided Id.
-- =============================================
CREATE PROCEDURE [dbo].[ModuleGetById]
    @Id INT
AS
BEGIN
    SELECT	Id, Name, DateCreated, UserCreated, DateModified, UserModified
    FROM	Modules
    WHERE	Id = @Id
	        AND IsDeleted = 0;
END;
