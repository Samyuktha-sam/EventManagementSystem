CREATE PROCEDURE [dbo].[EventsOrderByDate]
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        Name,  
        StartDateTime
    FROM    
        Events
    WHERE   
        IsDeleted = 0;
END;
