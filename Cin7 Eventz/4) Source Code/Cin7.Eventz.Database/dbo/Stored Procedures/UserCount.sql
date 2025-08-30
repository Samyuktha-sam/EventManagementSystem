-- =============================================
-- Author:			Tharinda Kaushalya
-- Create date:		09/30/2024
-- Execute:			Tharinda Kaushalya
-- Execute date:	10/07/2024
-- Description:		Count total number of users
-- =============================================
CREATE PROCEDURE [dbo].[UserCount]
AS
BEGIN
    SELECT COUNT(Id) AS TotalUsers FROM Users;
END
