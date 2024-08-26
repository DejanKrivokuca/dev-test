/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TOfficialTournamentToGameType_SelectByFieldPaged
						
AUTHOR	:	Ignyte Software Inc © 2011 (DLG 5.0.0.8)
DATE	:	8/12/2024 2:32:23 PM

INPUTS	: 
		@Field varchar(100)
		@Value varchar(1000)
		@Value2 varchar(1000)
		@Operation varchar(10)
		@PageSize int
		@PageNumber int
		@OrderByStatement varchar(100)

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select the specified number of entries from the specified record number in the table'TOfficialTournamentToGameType' 
				using the value of the field specified
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TOfficialTournamentToGameType_SelectByFieldPaged]
@Field varchar(100),
@Value varchar(1000),
@Value2 varchar(1000)='',
@Operation varchar(10),
@PageSize int,
@PageNumber int,
@OrderByStatement varchar(100),
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON
SET @Value = REPLACE(@Value,'''','''''')
SET @Value2 = REPLACE(@Value2,'''','''''')
SET @OrderByStatement = REPLACE(@OrderByStatement,'''','''''')
-- SELECT row(s) from the table
DECLARE @Query nvarchar(max);


IF (@PageSize IS NULL OR @PageSize = 0 OR @PageNumber IS NULL OR @PageNumber = 0)
	EXEC gsp_TOfficialTournamentToGameType_SelectByField @Field, @Value, @Value2, @Operation, @dlgErrorCode
ELSE IF (@Value2 IS NOT NULL AND @Value2 <> '' AND @Operation = 'Between')
	BEGIN
	SET @Query = '
		SELECT *, ROW_NUMBER() OVER(ORDER BY '+ @OrderByStatement+') AS RowNumber
		FROM [dbo].[TOfficialTournamentToGameType]
		WHERE [' + REPLACE(@Field,']',']]') + '] BETWEEN  @Value AND @Value2
		ORDER BY RowNumber
		OFFSET (@PageNumber - 1) * @PageSize ROWS
		FETCH NEXT @PageSize ROWS ONLY'

		EXEC sp_executesql @Query,
			N'@Value nvarchar(max), @Value2 nvarchar(max), @PageSize int, @PageNumber int',
			@Value = @Value,
			@Value2 = @Value2,
			@PageSize = @PageSize,
			@PageNumber = @PageNumber;
	END 
ELSE IF (@OrderByStatement IS NULL OR @OrderByStatement = '')
	BEGIN
	SET @Query = '
		SELECT *, ROW_NUMBER() OVER(ORDER BY (SELECT NULL)) AS RowNumber
		FROM [dbo].[TOfficialTournamentToGameType] WHERE [' + REPLACE(@Field,']',']]') + ']' + @Operation + ' @Value
		ORDER BY RowNumber
		OFFSET (@PageNumber - 1) * @PageSize ROWS
		FETCH NEXT @PageSize ROWS ONLY'

		EXEC sp_executesql @Query,
			N'@Value nvarchar(max), @Value2 nvarchar(max), @PageSize int, @PageNumber int',
			@Value = @Value,
			@Value2 = @Value2,
			@PageSize = @PageSize,
			@PageNumber = @PageNumber;
	END
ELSE
	BEGIN
	SET @Query = '
		SELECT *, ROW_NUMBER() OVER(ORDER BY '+ @OrderByStatement + ') AS RowNumber
		FROM [dbo].[TOfficialTournamentToGameType] WHERE [' + REPLACE(@Field,']',']]') + ']' + @Operation + ' @Value
		ORDER BY RowNumber
		OFFSET (@PageNumber - 1) * @PageSize ROWS
		FETCH NEXT @PageSize ROWS ONLY'

		EXEC sp_executesql @Query,
			N'@Value nvarchar(max), @Value2 nvarchar(max), @PageSize int, @PageNumber int',
			@Value = @Value,
			@Value2 = @Value2,
			@PageSize = @PageSize,
			@PageNumber = @PageNumber;
	END


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR