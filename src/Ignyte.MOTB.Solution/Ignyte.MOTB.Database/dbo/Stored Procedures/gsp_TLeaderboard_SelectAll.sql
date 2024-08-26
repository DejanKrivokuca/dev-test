/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TLeaderboard_SelectAll
						
AUTHOR	:	Ignyte Software Inc © 2011 (DLG 4.0.8.0)
DATE	:	2/12/2024 10:19:04 AM

INPUTS	: 
		

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select all rows from the table 'TLeaderboard' 
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TLeaderboard_SelectAll]
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON

-- SELECT all row(s) from the table
declare @Query nvarchar(max);
set @Query='SELECT	[Key],[TOfficialTournamentToGameTypeKey],[TUserKey],[Points],[Position],[DateLastUpdated],[TStamp],[DateCreated],[CreatedBy],[LastUpdatedBy],[Source]
			FROM	[dbo].[TLeaderboard]'

 exec (@Query)
  
 select @dlgErrorCode = @@ERROR


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR