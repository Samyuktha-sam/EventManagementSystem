-- =============================================
-- Author:			Tharinda Kaushalya
-- Create date:		09/30/2024
-- Execute:			Tharinda Kaushalya
-- Execute date:	10/07/2024
-- Description:		Updates an existing UserGroup details corresponding to the Id if the Id is provided, or inserts a new UserGroup if the Id is not provided.
-- =============================================
CREATE PROCEDURE [dbo].[UserGroupSave]
    @Id				INT,
    @Name			VARCHAR(100),
    @TypeId			INT,
    @UserCreated	INT,
    @DateCreated	DATETIME,
    @UserModified	INT,
    @DateModified	DATETIME
AS
BEGIN
    IF (@Id > 0)
    BEGIN
        UPDATE	UserGroups
        SET		Name = @Name, @TypeId = @TypeId, UserCreated = @UserCreated, DateCreated = GETDATE(), DateModified = GETDATE(), UserModified = @UserModified   
        WHERE	Id = @Id
		        AND IsDeleted = 0;
    END
    ELSE
    BEGIN
        INSERT 
		INTO	UserGroups (Name, TypeId, UserCreated, DateCreated)
        VALUES	(@Name, @TypeId, @UserCreated, GETDATE());

        SELECT SCOPE_IDENTITY() AS NewId;
    END
END;
