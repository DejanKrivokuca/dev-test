/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TRandomPickEntry_SelectAll
						
AUTHOR	:	Ignyte Software © 2011 (DLG 5.0.14.3)
DATE	:	11/06/2025 15:36:42

INPUTS	: 
		

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select all rows from the table 'TRandomPickEntry' 
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TRandomPickEntry_SelectAll]
@whereClause NVARCHAR(MAX) = NULL,
@numberOfRecordsToReturn int = NULL,
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON

-- SELECT all row(s) from the table

DECLARE @sql NVARCHAR(MAX);

IF @numberOfRecordsToReturn IS NOT NULL
    BEGIN
        -- Limit the number of rows using TOP if @numberOfRecordsToReturn is provided
        SET @sql = 'SELECT TOP (' + CAST(@numberOfRecordsToReturn AS NVARCHAR) + ') * FROM [dbo].[TRandomPickEntry]';
    END
ELSE
    BEGIN
        -- If no limit, select all rows
        SET @sql = 'SELECT * FROM [dbo].[TRandomPickEntry]';
    END

IF @whereClause IS NOT NULL AND LTRIM(RTRIM(@whereClause)) <> ''
    BEGIN
        SET @sql = @sql  + @whereClause;
    END
	
-- Execute the dynamically built SQL query
EXEC sp_executesql @sql;

-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR