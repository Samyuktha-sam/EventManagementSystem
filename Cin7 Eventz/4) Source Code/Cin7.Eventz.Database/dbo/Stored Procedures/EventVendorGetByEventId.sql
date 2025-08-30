-- =============================================
-- Author:			Pooja Malagala
-- Create date:		09/30/2024
-- Execute:			Tharinda Kaushalya
-- Execute date:	10/07/2024
-- Description:		Retrieve vendor who is registered with event from EventVendors table corresponding to the EventId and VendorId.
-- =============================================
CREATE PROCEDURE [dbo].[EventVendorGetByEventId]
    @EventId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        EventId, 
        VendorId, 
        DateCreated, 
        UserCreated, 
        DateModified, 
        UserModified
    FROM 
        EventVendors 
    WHERE 
        EventId = @EventId
        AND IsDeleted = 0; 
END;
