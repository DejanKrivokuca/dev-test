/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : usp_TTraditionalEntry_GetFinalPick

AUTHOR	:	Claude
DATE	:	2026-02-09 09:00:00

INPUTS	:
		@TraditionalEntryKey (UNIQUEIDENTIFIER)

OUTPUTS	:
		The winner of the final game from user's bracket (highest round)
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will return the final pick (winner of highest round game) for a Traditional entry
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[usp_TTraditionalEntry_GetFinalPick]
@TraditionalEntryKey UNIQUEIDENTIFIER,
@dlgErrorCode int OUTPUT
AS
BEGIN
	SET NOCOUNT ON;

	SELECT TOP 1 t.[Key] AS TeamKey, t.[Name] AS TeamName
	FROM TTraditionalEntry TE
	JOIN TGame g ON g.TBracketKey = TE.TBracketKey
	JOIN TTeam t ON t.[Key] = g.WinnerTTeamKey
	WHERE TE.[Key] = @TraditionalEntryKey
	  AND g.WinnerTTeamKey IS NOT NULL
	ORDER BY g.RoundNumber DESC;

	-- Get the Error Code for the statement just executed
	SET @dlgErrorCode = @@ERROR
END
