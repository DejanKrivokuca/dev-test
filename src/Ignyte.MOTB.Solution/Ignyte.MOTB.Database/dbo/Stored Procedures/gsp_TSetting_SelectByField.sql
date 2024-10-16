/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TSetting_SelectByField
						
AUTHOR	:	Ignyte Software © 2011 (DLG 5.0.0.9)
DATE	:	2024-09-25 19:56:04

INPUTS	: 
		@Field varchar(100)
		@Value varchar(1000)
		@Value2 varchar(1000)
		@Operation varchar(10)

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select row(s) from the table 'TSetting' 
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TSetting_SelectByField]
@Field varchar(100),
@Value varchar(1000),
@Value2 varchar(1000)='',
@Operation varchar(10),
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON
SET @Value = REPLACE(@Value,'''','''''')
SET @Value2 = REPLACE(@Value2,'''','''''')
SET @Operation = REPLACE(@Operation,'''','''''')
-- SELECT row(s) from the table
DECLARE @Query nvarchar(2000)
DECLARE @ParamDefinition nvarchar(500)


SET @Query = N'SELECT *
			FROM [dbo].[TSetting] WHERE [' + REPLACE(@Field, ']', ']]') + ']'

IF @Value2 IS NOT NULL AND @Value2 <> ''
	BEGIN
	SET @Query = @Query + N' BETWEEN @Value AND @Value2'
		SET @ParamDefinition = N'@Value nvarchar(2000), @Value2 nvarchar(2000)'
		EXEC sp_executesql @Query, @ParamDefinition, @Value, @Value2
	END
ELSE
	BEGIN
	SET @Query = @Query + @Operation + N' @Value'
		SET @ParamDefinition = N'@Value nvarchar(2000)'
		EXEC sp_executesql @Query, @ParamDefinition, @Value
	END


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR