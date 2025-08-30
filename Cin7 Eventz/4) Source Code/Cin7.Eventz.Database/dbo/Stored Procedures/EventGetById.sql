-- =============================================
-- Author:			Pooja Malagala
-- Create date:		09/30/2024
-- Execute:			Tharinda Kaushalya
-- Execute date:	10/07/2024
-- Description:		Retrieve event details from Events table corresponding to the Id
-- =============================================
CREATE PROCEDURE [dbo].[EventGetById]
	@Id INT
AS
BEGIN
    SELECT	Id, TypeId, Venue, Name, Agenda, Description, StartDateTime, EndDateTime, IsPublic, Status, DateCreated, UserCreated, DateModified, UserModified
    FROM	Events
    WHERE	Id = @Id
	        AND IsDeleted = 0;
END;
