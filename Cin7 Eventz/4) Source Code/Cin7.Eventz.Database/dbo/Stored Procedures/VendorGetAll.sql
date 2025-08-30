-- =============================================
-- Author:			Samyuktha.V
-- Create date:		09/30/2024
-- Execute:			Tharinda Kaushalya
-- Execute date:	10/07/2024
-- Description:		Retrieves all records from the Vendors table.
-- =============================================
 CREATE PROCEDURE [dbo].[VendorGetAll]
AS
BEGIN
    SELECT	Id, Name, TypeId, Email, ContactNumber, DateCreated, UserCreated, DateModified, UserModified
    FROM	Vendors
	WHERE   IsDeleted = 0
	        AND IsDeleted = 0;
END;
