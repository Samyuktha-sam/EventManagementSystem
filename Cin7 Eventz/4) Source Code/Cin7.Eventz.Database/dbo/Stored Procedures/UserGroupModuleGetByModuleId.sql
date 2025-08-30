-- =============================================
-- Author:			Samyuktha.V
-- Create date:		09/30/2024
-- Execute:			Tharinda Kaushalya
-- Execute date:	10/07/2024
-- Description:		Retrieves details of a specific user group module from the UserGroupModules table based on the provided UserGroupId and ModuleId.
-- =============================================
CREATE PROCEDURE [dbo].[UserGroupModuleGetByModuleId]
    @ModuleId		INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT	UserGroupId, ModuleId, DateCreated, UserCreated, DateModified, UserModified
    FROM	UserGroupModules
    WHERE	ModuleId = @ModuleId
            AND IsDeleted = 0;
END;