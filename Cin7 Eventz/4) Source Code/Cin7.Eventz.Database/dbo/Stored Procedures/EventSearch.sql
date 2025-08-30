CREATE PROCEDURE [dbo].[EventSearch]      
   @Name	VARCHAR(255)            
AS
BEGIN
    SET NOCOUNT ON;

    SELECT	Id, TypeId, Venue, [Name], Agenda, [Description], StartDateTime, EndDateTime, IsPublic, [Status], DateCreated, UserCreated, DateModified, UserModified,[IsDeleted]
    FROM	Events
    WHERE	[Name] LIKE '%' + @Name + '%' 
			AND [IsDeleted] = 0;
END;
