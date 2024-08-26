/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TFantasyDraftedTeam_SelectByUQ_TFantasyDraftedTeam_TFantasyEntryKeyTTeamKey
						
AUTHOR	:	Ignyte Software Inc © 2011 (DLG 5.0.0.8)
DATE	:	8/12/2024 2:32:21 PM

INPUTS	: 
		@TFantasyEntryKey uniqueidentifier 
		@TTeamKey uniqueidentifier 

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select row(s) from the table 'TFantasyDraftedTeam'
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TFantasyDraftedTeam_SelectByUQ_TFantasyDraftedTeam_TFantasyEntryKeyTTeamKey]
@TFantasyEntryKey uniqueidentifier ,
@TTeamKey uniqueidentifier ,
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON

-- SELECT a row from the table
SELECT	[Key],[TFantasyEntryKey],[TTeamKey],[TStamp],[DateCreated],[CreatedBy],[LastUpdatedBy],[Source]
FROM	[dbo].[TFantasyDraftedTeam]
WHERE
	[TFantasyEntryKey] = @TFantasyEntryKey
 AND [TTeamKey] = @TTeamKey

-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR