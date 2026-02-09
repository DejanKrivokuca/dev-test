/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : usp_TRandomPickEntry_GetWinnerTeamsUnique

AUTHOR	:	Claude
DATE	:	2026-02-05 09:00:00

INPUTS	:
		@RandomPickEntryKey (UNIQUEIDENTIFIER)

OUTPUTS	:
		Picked team if it won at least one game in master bracket
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will return the picked team only if it won at least one game in the master bracket
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[usp_TRandomPickEntry_GetWinnerTeamsUnique]
@RandomPickEntryKey UNIQUEIDENTIFIER,
@dlgErrorCode int OUTPUT
AS
BEGIN
	SET NOCOUNT ON;

	SELECT DISTINCT
		t.[Key]  AS WinnerTeamKey,
		t.[Name] AS WinnerTeamName
	FROM TRandomPickEntry RPE
	JOIN TGroupToTournament GT ON GT.[Key] = RPE.TGroupToTournamentKey
	JOIN TTournament TT         ON TT.[Key] = GT.TTournamentKey
	JOIN TGame mb               ON mb.TBracketKey = TT.MasterTBracketKey
	                            AND mb.WinnerTTeamKey = RPE.TTeamKey
	JOIN TTeam t                ON t.[Key] = RPE.TTeamKey
	WHERE RPE.[Key] = @RandomPickEntryKey
	  AND mb.WinnerTTeamKey IS NOT NULL;

	-- Get the Error Code for the statment just executed
	SET @dlgErrorCode = @@ERROR
END