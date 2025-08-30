CREATE PROCEDURE [dbo].[EventNamesGetAll]
AS
BEGIN
    SELECT	
		Id, 
		Null AS TypeId, 
		Null AS Venue,
		Null AS Agenda, 
		Null AS Description, 
		Name,
		StartDateTime,
		Null AS EndDateTime,
		IsPublic,
		Null AS DateCreated, 
		Null AS UserCreated, 
		Null AS DateModified, 
		Null AS UserModified
    FROM	Events
    WHERE	IsDeleted = 0 AND IsPublic = 'True' AND Status = 'Active'
	ORDER BY StartDateTime ASC;
END;