-- =============================================
-- Author:			Tharinda Kaushalya
-- Create date:		09/30/2024
-- Execute:			Tharinda Kaushalya
-- Execute date:	10/15/2024
-- Description:		Retrieve all the user details according to searching terms.
-- =============================================
CREATE PROCEDURE [dbo].[UserSearch]      
   @FirstName	VARCHAR(255)            
AS
BEGIN
    SET NOCOUNT ON;

    SELECT	Id, FirstName, LastName, Email,''AS Password, GroupId, DateCreated, UserCreated, DateModified, UserModified,[IsDeleted]
    FROM	Users
    WHERE	[FirstName] LIKE '%' + @FirstName + '%' 
			AND [IsDeleted] = 0;
END;