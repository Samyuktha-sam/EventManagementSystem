-- =============================================
-- Author:			Tharinda Kaushalya
-- Create date:		09/30/2024
-- Execute:			Tharinda Kaushalya
-- Execute date:	10/07/2024
-- Description:		Updates an existing Resource details corresponding to the Id if the Id is provided, or inserts a new Resource if the Id is not provided.
-- =============================================
CREATE PROCEDURE [dbo].[ResourceSave]
    @Id				INT,
    @Name			VARCHAR(100),
    @ModuleId		INT,
    @UserCreated	INT,
    @DateCreated	DATETIME,
    @UserModified	INT,
    @DateModified	DATETIME
AS
BEGIN
    IF (@Id > 0)
    BEGIN
        UPDATE	Resources
        SET		Name = @Name, ModuleId = @ModuleId, UserModified = @UserModified, @DateModified = GETDATE()
        WHERE	Id = @Id
		        AND IsDeleted = 0;
    END
    ELSE
    BEGIN
        INSERT 
		INTO	Resources (Name, ModuleId, UserCreated, DateCreated)
        VALUES	(@Name, @ModuleId, @UserCreated, GETDATE());

        SELECT SCOPE_IDENTITY() AS NewId;
    END
END;
