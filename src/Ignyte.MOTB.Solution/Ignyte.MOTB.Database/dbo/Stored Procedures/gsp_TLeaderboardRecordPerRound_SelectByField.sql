/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TLeaderboardRecordPerRound_SelectByField
						
AUTHOR	:	Ignyte Software © 2011 (DLG 5.0.14.3)
DATE	:	3/10/2025 9:41:37 AM

INPUTS	: 
		@Field varchar(100)
		@Value varchar(1000)
		@Value2 varchar(1000)
		@Operation varchar(10)
		@OrderByField varchar(100)
		@OrderByDirection varchar(4)

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select row(s) from the table 'TLeaderboardRecordPerRound' 
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TLeaderboardRecordPerRound_SelectByField]
@Field varchar(100),
@Value varchar(1000),
@Value2 varchar(1000)='',
@Operation varchar(10),
@OrderByField varchar(100) = NULL,
@OrderByDirection varchar(4) = 'ASC', 
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON
SET @Value = REPLACE(@Value,'''','''''')
SET @Value2 = REPLACE(@Value2,'''','''''')
SET @Operation = REPLACE(@Operation,'''','''''')
SET @OrderByField = ISNULL(@OrderByField, '')
-- SELECT row(s) from the table
DECLARE @Query nvarchar(2000)
DECLARE @ParamDefinition nvarchar(500)


SET @Query = N'SELECT *
			FROM [dbo].[TLeaderboardRecordPerRound] WHERE [' + REPLACE(@Field, ']', ']]') + ']'

IF @Value2 IS NOT NULL AND @Value2 <> ''
	BEGIN
	SET @Query = @Query + N' BETWEEN @Value AND @Value2'
		SET @ParamDefinition = N'@Value nvarchar(2000), @Value2 nvarchar(2000)'
	END
ELSE
	BEGIN
	SET @Query = @Query + @Operation + N' @Value'
		SET @ParamDefinition = N'@Value nvarchar(2000)'
	END

-- Check if the OrderByField and OrderByDirection are provided
IF @OrderByField IS NOT NULL AND @OrderByField <> ''
BEGIN    
    SET @OrderByDirection = UPPER(ISNULL(@OrderByDirection, 'ASC')) -- Default to ASC if not specified
	
	-- Append the ORDER BY clause to the query
    SET @Query = @Query + N' ORDER BY [' + REPLACE(@OrderByField, ']', ']]') + N'] ' + @OrderByDirection
END

-- Execute the final query with correct parameters
IF @Value2 IS NOT NULL AND @Value2 <> ''
BEGIN
    EXEC sp_executesql @Query, @ParamDefinition, @Value, @Value2
END
ELSE
BEGIN
    EXEC sp_executesql @Query, @ParamDefinition, @Value
END


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR