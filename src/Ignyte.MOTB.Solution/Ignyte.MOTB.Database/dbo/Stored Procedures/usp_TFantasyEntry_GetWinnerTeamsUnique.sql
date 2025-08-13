/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : usp_TFantasyEntry_GetWinnerTeamsUnique
						
AUTHOR	:	Dejan Krivokuca
DATE	:	2025-08-13 09:30:00

INPUTS	: 
		@FantasyEntryKey (UNIQUEIDENTIFIER)

OUTPUTS	: 
		DISTINCT drafted teams that have wins for this entry
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select all Distinct teams with wins guessed right in Fantasy Entry
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[usp_TFantasyEntry_GetWinnerTeamsUnique]
@FantasyEntryKey UNIQUEIDENTIFIER,
@dlgErrorCode int OUTPUT
AS
BEGIN
	SET NOCOUNT ON;

	;WITH EntryCtx AS (
		SELECT 
			FE.[Key]            AS FantasyEntryKey,
			TT.MasterTBracketKey
		FROM TFantasyEntry FE
		JOIN TGroupToTournament GT  ON GT.[Key] = FE.TGroupToTournamentKey
		JOIN TTournament TT         ON TT.[Key] = GT.TTournamentKey
		WHERE FE.[Key] = @FantasyEntryKey
	)
	SELECT DISTINCT
		t.[Key]  AS WinnerTeamKey,
		t.[Name] AS WinnerTeamName
	FROM EntryCtx c
	JOIN TFantasyDraftedTeam fdt ON fdt.TFantasyEntryKey = c.FantasyEntryKey
	JOIN TGame mb                ON mb.TBracketKey = c.MasterTBracketKey
								AND mb.WinnerTTeamKey = fdt.TTeamKey
	JOIN TTeam t                 ON t.[Key] = fdt.TTeamKey
	WHERE mb.WinnerTTeamKey IS NOT NULL
	ORDER BY t.[Name];

	-- Get the Error Code for the statment just executed
	SET @dlgErrorCode = @@ERROR
END
