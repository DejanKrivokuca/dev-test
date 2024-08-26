/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TLeaderboard_SelectAllByForeignKeyTOfficialTournamentToGameTypeKeyPaged
						
AUTHOR	:	Ignyte Software Inc © 2011 (DLG 4.0.8.0)
DATE	:	2/12/2024 10:19:04 AM

INPUTS	:
		@PageSize int
		@SkipPages int
		@OrderByStatement varchar(100)
		@Key uniqueidentifier 
		
		
OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select a row from the table 'TLeaderboard' 
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TLeaderboard_SelectAllByForeignKeyTOfficialTournamentToGameTypeKeyPaged]
@PageSize int,
@SkipPages int,
@OrderByStatement varchar(100),
@Key uniqueidentifier ,
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON

-- SELECT a row from the table

if(@PageSize IS NOT NULL AND @PageSize <> '')
	SELECT TOP (@PageSize) *
	FROM (SELECT	[Key],[TOfficialTournamentToGameTypeKey],[TUserKey],[Points],[Position],[DateLastUpdated],[TStamp],[DateCreated],[CreatedBy],[LastUpdatedBy],[Source], ROW_NUMBER() OVER(ORDER BY @OrderByStatement) AS SortRow 
			FROM	[dbo].[TLeaderboard]
			WHERE [TOfficialTournamentToGameTypeKey] = @Key) AS query 
	WHERE query.SortRow > @SkipPages * @PageSize

 SELECT @dlgErrorCode = @@ERROR


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR