-- =============================================
-- Author:			Samyuktha.V
-- Create date:		09/30/2024
-- Execute:			Tharinda Kaushalya
-- Execute date:	10/07/2024
-- Description:		Retrieves a list of vendors by searching for partial matches on the vendor's Name and VendorTypeName.
-- =============================================
CREATE PROCEDURE [dbo].[VendorSearch] 
    @Name VARCHAR(100)   
AS
BEGIN
    SELECT	Id, TypeId, Name, Email, ContactNumber, DateCreated, UserCreated, DateModified, UserModified, IsDeleted
    FROM	Vendors
			
    WHERE	Name LIKE '%' + @Name + '%'
			AND IsDeleted = 0;
END;
