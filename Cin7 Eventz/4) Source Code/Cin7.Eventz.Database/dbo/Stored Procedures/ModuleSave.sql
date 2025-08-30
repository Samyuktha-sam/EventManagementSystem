-- =============================================
-- Author:			Pooja Malagala
-- Create date:		09/30/2024
-- Execute:			Tharinda Kaushalya
-- Execute date:	10/07/2024
-- Description:		Updates an existing Module details corresponding to the Id if the Id is provided, or inserts a new Resource if the Id is not provided.
-- =============================================
CREATE PROCEDURE [dbo].[ModuleSave]
	@Id				INT ,
    @Name			VARCHAR(100),
    @UserCreated	INT,
    @UserModified	INT 
AS
BEGIN
	IF (@Id > 0)
	BEGIN
		UPDATE	Modules
        SET		Name = @Name, DateModified = GETDATE(), UserModified = @UserModified
        WHERE	Id = @Id
		        AND IsDeleted = 0;
	END
	ELSE
	BEGIN
		INSERT 
		INTO	Modules(Name,DateCreated, UserCreated)
		VALUES	(@Name, GETDATE(), @UserCreated);

		SELECT SCOPE_IDENTITY() AS NewId;
		END
END;
