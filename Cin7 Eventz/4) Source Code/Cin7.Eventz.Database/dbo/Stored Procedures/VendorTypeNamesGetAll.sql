CREATE PROCEDURE [dbo].[VendorTypeNamesGetAll]
AS
BEGIN
    SELECT	
		Id, 
		Name
    FROM	VendorTypes
    WHERE	IsDeleted = 0;
END;