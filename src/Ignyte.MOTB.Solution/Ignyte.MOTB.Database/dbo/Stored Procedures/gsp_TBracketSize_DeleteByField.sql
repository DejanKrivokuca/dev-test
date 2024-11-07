/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TBracketSize_DeleteByField
						
AUTHOR	:	Ignyte Software © 2011 (DLG 5.0.10.3)
DATE	:	2024-10-23 09:55:20

INPUTS	: 
		@Field varchar(100)
		@Value varchar(1000)

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will delete row(s) from the table 'TBracketSize'
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TBracketSize_DeleteByField]
@Field varchar(100),
@Value varchar(1000),
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON
-- DELETE row(s) from the table
DECLARE @query nvarchar(2000)
DECLARE @ParamDefinition nvarchar(500)
SET @ParamDefinition = '@Value nvarchar(2000)'
DECLARE @FieldValue nvarchar(2000)
SET @FieldValue = REPLACE(@Value, '''', '''''')


SET @query = 'DELETE FROM [dbo].[TBracketSize] WHERE [' + @Field + '] = @Value'
EXEC sp_executesql @query, @ParamDefinition, @Value = @FieldValue


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR