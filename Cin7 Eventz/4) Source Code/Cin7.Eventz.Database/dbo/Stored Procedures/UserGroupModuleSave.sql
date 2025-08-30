-- =============================================
-- Author:			Samyuktha.V
-- Create date:		09/30/2024
-- Execute:			Tharinda Kaushalya
-- Execute date:	10/07/2024
-- Description:		Updates an existing record in the UserGroupModules table if both UserGroupId and ModuleId are provided; otherwise, it inserts a new record and returns the newly created ID.
-- =============================================
CREATE PROCEDURE [dbo].[UserGroupModuleSave]
    @UserGroupId	INT,
    @ModuleId		INT,
    @UserCreated	INT,
    @DateCreated	DATETIME,
    @UserModified	INT,
    @DateModified	DATETIME
AS
BEGIN
    IF (@UserGroupId > 0 AND @ModuleId > 0)
    BEGIN
        UPDATE	UserGroupModules
        SET		UserModified = @UserModified, DateModified = @DateModified 
        WHERE	UserGroupId = @UserGroupId 
		        AND ModuleId = @ModuleId
		        AND IsDeleted = 0;
    END
    ELSE
    BEGIN
        INSERT 
		INTO	UserGroupModules (UserCreated, DateCreated, UserModified, DateModified)
        VALUES	(@UserCreated, GETDATE(), @UserModified, GETDATE());

        SELECT SCOPE_IDENTITY() AS NewId;
    END
END;
