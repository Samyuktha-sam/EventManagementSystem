-- =============================================
-- Author:			Samyuktha.V
-- Create date:		09/30/2024
-- Execute:			Tharinda Kaushalya
-- Execute date:	10/07/2024
-- Description:		Retrieves the vendor type's details for the specified Id.
-- =============================================
CREATE PROCEDURE [dbo].[VendorTypeGetById]
    @Id INT
AS
BEGIN
    SELECT	Id, Name, DateCreated, UserCreated, DateModified, UserModified
    FROM	VendorTypes
    WHERE	Id = @Id
	        AND IsDeleted = 0;
END;
