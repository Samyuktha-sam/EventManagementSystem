-- =============================================
-- Author:			Pooja Malagala
-- Create date:		09/30/2024
-- Execute:			Tharinda Kaushalya
-- Execute date:	10/07/2024
-- Description:		Retrieve event type from EventTypes table corresponding to the Id.
-- =============================================
CREATE PROCEDURE [dbo].[EventTypeGetById]
	@Id INT
AS
BEGIN
    SELECT	Id, Name, Description, DateCreated, UserCreated, DateModified, UserModified
    FROM	EventTypes
    WHERE	Id = @Id
	        AND IsDeleted = 0;
END;
