-- =============================================
-- Author:			Tharinda Kaushalya
-- Create date:		09/30/2024
-- Execute:			Tharinda Kaushalya
-- Execute date:	10/07/2024
-- Description:		Updates an existing user-event record if both UserId and EventId are provided, or inserts a new user-event record if they are not provided.
-- =============================================
CREATE PROCEDURE [dbo].[UserEventSave]
    @UserId			INT,
    @EventId		INT,
    @UserCreated	INT,
    @DateCreated	DATETIME,
    @UserModified	INT,
    @DateModified	DATETIME
AS
BEGIN
    IF (@UserId > 0 AND @EventId > 0)
    BEGIN
        UPDATE	UserEvents
        SET		UserModified = @UserModified, DateModified = GETDATE()           
        WHERE	UserId = @UserId
				AND IsDeleted = 0;
    END
    ELSE
    BEGIN
        INSERT 
		INTO	UserEvents (UserId, EventId, UserCreated, DateCreated)
        VALUES	(@UserId, @EventId, @UserCreated, GETDATE());

        SELECT SCOPE_IDENTITY() AS NewId;
    END
END;
