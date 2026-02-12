/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TOfficialTournamentToGameType_DeleteByField
						
AUTHOR	:	Ignyte Software © 2011 (DLG 5.0.14.3)
DATE	:	2/10/2026 2:05:27 PM

INPUTS	: 
		@Field varchar(100)
		@Value varchar(1000)

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will delete row(s) from the table 'TOfficialTournamentToGameType'
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TOfficialTournamentToGameType_DeleteByField]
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


SET @query = 'DELETE FROM [dbo].[TOfficialTournamentToGameType] WHERE [' + @Field + '] = @Value'
EXEC sp_executesql @query, @ParamDefinition, @Value = @FieldValue


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR