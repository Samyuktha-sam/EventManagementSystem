-- =============================================
-- Author:			Pooja Malagala
-- Create date:		09/30/2024
-- Execute:			Tharinda Kaushalya
-- Execute date:	10/07/2024
-- Description:		Save new event and vendor in the EventVendors table and Update event and vendor details corresponding to the EventId and VenderId.
-- =============================================
CREATE PROCEDURE [dbo].[EventVendorSave]
    @EventId		INT,
    @VendorId		INT,
    @UserCreated	INT,
    @DateCreated	DATETIME,
    @UserModified	INT,
    @DateModified	DATETIME
AS
BEGIN
    IF (@EventId > 0 AND @VendorId > 0)
    BEGIN
        UPDATE	EventVendors
        SET		UserModified = @UserModified, DateModified = @DateModified 
		WHERE	EventId =@EventId 
				AND VendorId = @VendorId
				AND IsDeleted = 0;
    END
    ELSE
    BEGIN
        INSERT 
		INTO	EventVendors (EventId, VendorId, UserCreated, DateCreated, UserModified, DateModified)
        VALUES	(@EventId, @VendorId, @UserCreated, GETDATE(), @UserModified, GETDATE());

        SELECT SCOPE_IDENTITY() AS NewId;
    END
END;
