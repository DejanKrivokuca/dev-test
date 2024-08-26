/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TLeaderboard_Exists
						
AUTHOR	:	Ignyte Software Inc © 2011 (DLG 4.0.8.0)
DATE	:	2/12/2024 10:19:04 AM

INPUTS	: 
		@Field varchar(100)
		@Value varchar(1000)

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will check if the row exists in the table 'TLeaderboard' or not
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TLeaderboard_Exists]
@Field varchar(100),
@Value varchar(1000),
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON
-- SELECT row from the table
DECLARE @query nvarchar(2000)
DECLARE @ParamDefinition nvarchar(500)
SET @ParamDefinition = '@Value nvarchar(2000)'
DECLARE @FieldValue nvarchar(2000)
SET @FieldValue = REPLACE(@Value, '''', '''''')


SET @query = 'SELECT CASE WHEN EXISTS (SELECT 1
FROM [dbo].[TLeaderboard] WITH (NOLOCK)
WHERE [' + @Field + '] = @Value)
THEN CAST (1 AS BIT)
ELSE CAST (0 AS BIT) END'
EXEC sp_executesql @query, @ParamDefinition, @Value = @FieldValue


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR