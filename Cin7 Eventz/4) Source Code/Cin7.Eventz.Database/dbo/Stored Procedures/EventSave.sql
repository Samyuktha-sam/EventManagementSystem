-- =============================================
-- Author:			Pooja Malagala
-- Create date:		09/30/2024
-- Execute:			Tharinda Kaushalya
-- Execute date:	10/07/2024
-- Description:		Updates an existing Event details corresponding to the Id if the Id is provided, or inserts a new event if the Id is not provided.
-- =============================================
CREATE PROCEDURE [dbo].[EventSave]
    @Id				INT,
    @TypeId			INT,
    @Venue			VARCHAR(255),
    @Name			VARCHAR(255),
    @Agenda			NVARCHAR(MAX) = NULL,
    @Description	VARCHAR(255) = NULL,
    @StartDateTime	DATETIME,
    @EndDateTime	DATETIME,
    @IsPublic		BIT,
    @Status			VARCHAR(50) = NULL,
    @UserCreated	INT,
    @UserModified	INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF (@StartDateTime < '1753-01-01' OR @StartDateTime IS NULL)
    BEGIN
        SET @StartDateTime = '1753-01-01';
    END

    IF (@EndDateTime < '1753-01-01' OR @EndDateTime IS NULL)
    BEGIN
        SET @EndDateTime = '1753-01-01'; 
    END

    IF (@Id > 0)
    BEGIN
        UPDATE	Events
        SET		TypeId = @TypeId, Venue = @Venue, Name = @Name, Agenda = @Agenda, 
				Description = @Description, StartDateTime = @StartDateTime, EndDateTime = @EndDateTime, 
				IsPublic = @IsPublic, Status = @Status, DateModified = GETDATE(), UserModified = @UserModified
        WHERE	Id = @Id
		        AND IsDeleted = 0;
    END
    ELSE
    BEGIN
        INSERT 
		INTO	Events (TypeId, Venue, Name, Agenda, Description, StartDateTime, EndDateTime, 
                        IsPublic, Status, DateCreated, UserCreated)
        VALUES	(@TypeId, @Venue, @Name, @Agenda, @Description, 
                ISNULL(@StartDateTime, '1753-01-01'), ISNULL(@EndDateTime, '1753-01-01'),
                @IsPublic, @Status, GETDATE(), @UserCreated);

        SELECT SCOPE_IDENTITY() AS NewId;
    END
END;
