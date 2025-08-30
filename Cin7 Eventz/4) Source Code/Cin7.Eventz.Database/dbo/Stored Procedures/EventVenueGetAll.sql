CREATE PROCEDURE [dbo].[EventVenueGetAll]
AS
BEGIN
    SET NOCOUNT ON;

    SELECT	Id, Venue
    FROM    Events
	WHERE   IsDeleted = 0;
END;
