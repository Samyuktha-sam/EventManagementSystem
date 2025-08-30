CREATE PROCEDURE [dbo].[EventTypeNamesGetAll]
AS
BEGIN
    SET NOCOUNT ON;

    SELECT	
		Id, 
		Name
    FROM	EventTypes 
	WHERE   IsDeleted = 0;
END;