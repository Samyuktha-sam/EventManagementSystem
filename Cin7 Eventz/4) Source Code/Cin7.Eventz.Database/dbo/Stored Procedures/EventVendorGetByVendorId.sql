-- =============================================
-- Author:		Tharinda kaushalya
-- Create date: 2024.12.05
-- Description:	Retrieve Events which Vendor registered from EventVendors table corresponding to the EventId and VendorId.
-- =============================================
CREATE PROCEDURE [dbo].[EventVendorGetByVendorId] 
	@VendorId INT
AS
BEGIN
	SET NOCOUNT ON;

    SELECT	EventId, VendorId, DateCreated, UserCreated, DateModified, UserModified
    FROM	EventVendors
    WHERE	VendorId = @VendorId
			AND IsDeleted = 0;
END