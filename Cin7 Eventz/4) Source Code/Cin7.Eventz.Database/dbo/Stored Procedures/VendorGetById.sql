-- =============================================
-- Author:			Samyuktha.V
-- Create date:		09/30/2024
-- Execute:			Tharinda Kaushalya
-- Execute date:	10/07/2024
-- Description:		Retrieve Vendor details from Vendors table corresponding to the Id
-- =============================================
CREATE PROCEDURE [dbo].[VendorGetById]
    @Id INT
AS
BEGIN
    SELECT	Id, TypeId, Name, Email, ContactNumber, DateCreated, UserCreated, DateModified, UserModified
    FROM	Vendors
    WHERE	Id = @Id
	        AND IsDeleted = 0;
END;
