/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TLeaderboard_SelectByFieldPaged
						
AUTHOR	:	Ignyte Software Inc © 2011 (DLG 4.0.8.0)
DATE	:	2/12/2024 10:19:04 AM

INPUTS	: 
		@Field varchar(100)
		@Value varchar(1000)
		@Value2 varchar(1000)
		@Operation varchar(10)
		@PageSize int
		@SkipPages int
		@OrderByStatement varchar(100)

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select the specified number of entries from the specified record number in the table'TLeaderboard' 
				using the value of the field specified
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TLeaderboard_SelectByFieldPaged]
@Field varchar(100),
@Value varchar(1000),
@Value2 varchar(1000)='',
@Operation varchar(10),
@PageSize int,
@SkipPages int,
@OrderByStatement varchar(100),
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON
SET @Value = REPLACE(@Value,'''','''''')
SET @Value2 = REPLACE(@Value2,'''','''''')
-- SELECT row(s) from the table
DECLARE @Query nvarchar(max);

IF @Value2 IS NOT NULL AND @Value2 <> ''
	SET @Query = 'SELECT [Key],[TOfficialTournamentToGameTypeKey],[TUserKey],[Points],[Position],[DateLastUpdated],[TStamp],[DateCreated],[CreatedBy],[LastUpdatedBy],[Source], ROW_NUMBER() OVER(ORDER BY ['+ @OrderByStatement+']) AS SortRow
			FROM [dbo].[TLeaderboard] WHERE [' + REPLACE(@Field,']',']]') + '] BETWEEN  @Value AND @Value2'
ELSE
	SET @Query = 'SELECT [Key],[TOfficialTournamentToGameTypeKey],[TUserKey],[Points],[Position],[DateLastUpdated],[TStamp],[DateCreated],[CreatedBy],[LastUpdatedBy],[Source], ROW_NUMBER() OVER(ORDER BY ['+ @OrderByStatement + ']) AS SortRow
			FROM [dbo].[TLeaderboard] WHERE [' + REPLACE(@Field,']',']]') + ']' + @Operation + ' @Value'

IF (@PageSize IS NOT NULL AND @PageSize <> '')
	SET @Query = 'SELECT TOP (@PageSize) * FROM (' + @Query + ') AS query 
	WHERE query.SortRow > (@SkipRows * @PageSize)';

EXEC sp_executesql @Query,
		N'@Value nvarchar(max), @Value2 nvarchar(max), @PageSize int, @SkipRows int',
		@Value = @Value,
		@Value2 = @Value2,
		@PageSize = @PageSize,
		@SkipRows = @SkipPages;


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR