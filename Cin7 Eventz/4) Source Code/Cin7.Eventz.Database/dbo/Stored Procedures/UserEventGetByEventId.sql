-- =============================================
-- Author:			Tharinda Kaushalya
-- Create date:		09/30/2024
-- Execute:			Tharinda Kaushalya
-- Execute date:	10/07/2024
-- Description:		Retrieves details of a specific user-event relationship based on the provided UserId and EventId.
-- =============================================
CREATE PROCEDURE [dbo].[UserEventGetByEventId]
    @EventId		INT
AS
BEGIN
    SELECT	UserId, EventId, DateCreated, UserCreated, DateModified, UserModified
    FROM	UserEvents
    WHERE	EventId = @EventId
			AND IsDeleted = 0;
END;