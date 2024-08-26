/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TLeaderboard_SelectAllPaged
						
AUTHOR	:	Ignyte Software Inc © 2011 (DLG 4.0.8.0)
DATE	:	2/12/2024 10:19:04 AM

INPUTS	: 
		@PageSize int
		@SkipPages int
		@OrderByStatement varchar(100)
		

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select the specified number of entries from the specified record number in the table 'TLeaderboard'
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TLeaderboard_SelectAllPaged]
@PageSize int=null,
@SkipPages int=null,
@OrderByStatement varchar(100)=null,
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON

-- SELECT all row(s) from the table
DECLARE @Query nvarchar(max);

if(@PageSize is null or @PageSize=0 or @SkipPages is null  or @OrderByStatement is null or @OrderByStatement='')
begin
Exec gsp_TLeaderboard_SelectAll @dlgErrorCode=@dlgErrorCode
end
else
begin
SET @Query='SELECT	[Key],[TOfficialTournamentToGameTypeKey],[TUserKey],[Points],[Position],[DateLastUpdated],[TStamp],[DateCreated],[CreatedBy],[LastUpdatedBy],[Source], ROW_NUMBER() OVER(ORDER BY ['+ @OrderByStatement+']) AS SortRow 
			FROM	[dbo].[TLeaderboard]'

if(@PageSize is not null and @PageSize<>'')
begin
	SET @Query = N'
            SELECT TOP (@PageSize) *
            FROM (
                ' + @Query + '
            ) AS query
            WHERE query.SortRow > (@SkipRows * @PageSize)';
	
EXEC sp_executesql @Query,
                           N'@PageSize int, @SkipRows int',
                           @PageSize = @PageSize,
                           @SkipRows = @SkipPages;
end
else
begin
 EXEC (@Query)
end
end

  
 SELECT @dlgErrorCode = @@ERROR


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR