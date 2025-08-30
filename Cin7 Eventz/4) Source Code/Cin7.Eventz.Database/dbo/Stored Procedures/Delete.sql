-- =============================================
-- Author:			Samyuktha Vimalanathan
-- Create date:		10/31/2024
-- Execute date:	11/06/2024
-- Description:		Dynamic deletion of a record by Id from a specified table
-- =============================================

CREATE PROCEDURE [dbo].[Delete]
    @TableName NVARCHAR(100),
    @Id INT
AS
BEGIN
    DECLARE @SQL NVARCHAR(100)= FORMATMESSAGE(N'UPDATE [%s] SET IsDeleted = 1 WHERE Id = @IdParam', @TableName);

    EXEC sp_executesql @SQL, N'@IdParam INT', @IdParam = @Id;
END;
