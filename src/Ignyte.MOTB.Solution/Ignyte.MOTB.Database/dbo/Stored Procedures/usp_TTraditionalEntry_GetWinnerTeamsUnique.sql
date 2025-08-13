/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : usp_TTraditionalEntry_GetWinnerTeamsUnique
                        
AUTHOR	:	Dejan Krivokuca
DATE	:	2025-08-13 09:30:00

INPUTS	: 
        @TraditionalEntryKey (UNIQUEIDENTIFIER)

OUTPUTS	: 
        DISTINCT teams that are winners for this entry
        @Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select all Distinct teams with wins guessed right in Traditional Entry
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[usp_TTraditionalEntry_GetWinnerTeamsUnique]
@TraditionalEntryKey UNIQUEIDENTIFIER,
@dlgErrorCode int OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    ;WITH EntryCtx AS (
        SELECT 
            TE.[Key]            AS TraditionalEntryKey,
            TE.TBracketKey      AS UserBracketKey,
            TT.MasterTBracketKey
        FROM TTraditionalEntry TE
        JOIN TGroupToTournament GT  ON GT.[Key] = TE.TGroupToTournamentKey
        JOIN TTournament TT         ON TT.[Key] = GT.TTournamentKey
        WHERE TE.[Key] = @TraditionalEntryKey
    )
    SELECT DISTINCT
        w.[Key]  AS WinnerTeamKey,
        w.[Name] AS WinnerTeamName
    FROM EntryCtx c
    JOIN TGame mb 
        ON mb.TBracketKey = c.MasterTBracketKey
    JOIN TGame ub 
        ON ub.TBracketKey = c.UserBracketKey
        AND ub.RoundNumber = mb.RoundNumber
        AND ub.GameNumber = mb.GameNumber
    JOIN TTeam w 
        ON w.[Key] = mb.WinnerTTeamKey
    WHERE mb.WinnerTTeamKey IS NOT NULL
        AND ub.WinnerTTeamKey = mb.WinnerTTeamKey
    ORDER BY w.[Name];

    -- Get the Error Code for the statment just executed
        SET @dlgErrorCode = @@ERROR
END