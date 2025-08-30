-- =============================================
-- Author:			Samyuktha.V
-- Create date:		09/30/2024
-- Execute:			Tharinda Kaushalya
-- Execute date:	10/07/2024
-- Description:		Updates an existing vendor record in the Vendors table if the Id is provided; otherwise, it inserts a new vendor record and returns the newly created vendor ID.
-- =============================================
CREATE PROCEDURE [dbo].[VendorSave]
    @Id				INT,
    @TypeId			INT,
    @Name			VARCHAR(255),
    @Email          VARCHAR(255),
    @ContactNumber  VARCHAR(255),
    @UserCreated	INT,
    @DateCreated	DATETIME,
    @UserModified	INT,
    @DateModified	DATETIME
AS
BEGIN
    SET NOCOUNT ON;

    IF (@Id > 0)
    BEGIN
        UPDATE	Vendors
        SET		TypeId = @TypeId, Name = @Name, Email = @Email, ContactNumber =@ContactNumber, DateModified = GETDATE(), UserModified = @UserModified
        WHERE	Id = @Id
		        AND IsDeleted = 0;
    END
    ELSE
    BEGIN
        INSERT 
		INTO	Vendors (TypeId,  Name, Email, ContactNumber, DateCreated, UserCreated)
        VALUES	(@TypeId,  @Name, @Email, @ContactNumber, GETDATE(), @UserCreated);

        SELECT SCOPE_IDENTITY() AS NewId;
    END
END;