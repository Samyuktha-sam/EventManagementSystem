CREATE PROCEDURE [dbo].[VendorNamesGetAll]
AS
BEGIN
    SELECT	
		Id
		Name
    FROM	Vendors
	WHERE   IsDeleted = 0;
END;