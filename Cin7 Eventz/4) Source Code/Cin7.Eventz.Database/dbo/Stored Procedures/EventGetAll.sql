CREATE PROCEDURE [dbo].[EventGetAll]
AS
BEGIN
    SET NOCOUNT ON;

    SELECT	Id, TypeId, Venue, Name, Agenda, Description, StartDateTime, EndDateTime, IsPublic, Status, DateCreated, UserCreated, DateModified, UserModified
    FROM	Events 
	WHERE   IsDeleted = 0;
END;