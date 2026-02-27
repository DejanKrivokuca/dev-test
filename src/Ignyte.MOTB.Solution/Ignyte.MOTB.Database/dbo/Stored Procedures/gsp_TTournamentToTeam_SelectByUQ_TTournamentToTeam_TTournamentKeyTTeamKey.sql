/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TTournamentToTeam_SelectByUQ_TTournamentToTeam_TTournamentKeyTTeamKey
						
AUTHOR	:	Ignyte Software © 2011 (DLG 5.0.14.3)
DATE	:	2/24/2026 6:49:47 PM

INPUTS	: 
		@TTeamKey uniqueidentifier 
		@TTournamentKey uniqueidentifier 

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select row(s) from the table 'TTournamentToTeam'
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TTournamentToTeam_SelectByUQ_TTournamentToTeam_TTournamentKeyTTeamKey]
@TTeamKey uniqueidentifier ,
@TTournamentKey uniqueidentifier ,
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON

-- SELECT a row from the table
SELECT	[Key],[TTournamentKey],[TTeamKey],[TConferenceKey],[Conference],[OverallRecord],[ConferenceRecord],[Seed],[FantasyValue],[TStamp],[DateCreated],[CreatedBy],[LastUpdatedBy],[Source]
FROM	[dbo].[TTournamentToTeam]
WHERE
	[TTeamKey] = @TTeamKey
 AND [TTournamentKey] = @TTournamentKey

-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR