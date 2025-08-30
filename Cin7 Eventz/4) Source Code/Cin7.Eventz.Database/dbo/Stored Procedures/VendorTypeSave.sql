-- =============================================
-- Author:			Samyuktha.V
-- Create date:		09/30/2024
-- Execute:			Tharinda Kaushalya
-- Execute date:	10/07/2024
-- Description:		Updates an existing vendor type if the Id is provided, or inserts a new vendor type if the Id is not provided.
-- =============================================
CREATE PROCEDURE [dbo].[VendorTypeSave]
    @Id				INT,
    @Name			VARCHAR(100),
    @UserCreated	INT,
    @DateCreated	DATETIME,
    @UserModified	INT,
    @DateModified	DATETIME
AS
BEGIN
    IF (@Id > 0)
    BEGIN
        UPDATE	VendorTypes
        SET		Name = @Name, DateModified = GETDATE(), UserModified = @UserModified
        WHERE	Id = @Id
		        AND IsDeleted = 0;
    END
    ELSE
    BEGIN
        INSERT 
		INTO	VendorTypes (Name, UserCreated, DateCreated)
        VALUES	(@Name, @UserCreated, GETDATE());

        SELECT SCOPE_IDENTITY() AS NewId;
    END
END;
