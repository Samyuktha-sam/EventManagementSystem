-- =============================================
-- Author:			Pooja Malagala
-- Create date:		09/30/2024
-- Execute:			Tharinda Kaushalya
-- Execute date:	10/07/2024
-- Description:		Save new event type details in the EventTypes table and Update event type details corresponding to the Id.
-- =============================================
CREATE PROCEDURE [dbo].[EventTypeSave]
    @Id				INT,
    @Name			VARCHAR(100),
    @Description	VARCHAR(MAX),
    @UserCreated	INT,
    @DateCreated	DATETIME,
    @UserModified	INT,
    @DateModified	DATETIME
AS
BEGIN
    IF (@Id > 0)
    BEGIN
        UPDATE	EventTypes
        SET		Name = @Name, Description = @Description, DateModified = GETDATE(), UserModified = @UserModified
        WHERE	Id = @Id
		        AND IsDeleted = 0;
    END
    ELSE
    BEGIN
        INSERT 
		INTO	EventTypes (Name, Description, UserCreated, DateCreated, UserModified, DateModified)
        VALUES	(@Name, @Description, @UserCreated, GETDATE(), @UserModified, GETDATE());

        SELECT SCOPE_IDENTITY() AS NewId;
    END
END;