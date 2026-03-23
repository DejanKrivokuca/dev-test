/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : usp_TTournamentToTeam_SelectByMasterBracket

AUTHOR  : Dejan Krivokuca
DATE    : 2026-03-19

INPUTS  :
        @TournamentKey UNIQUEIDENTIFIER - The tournament to get teams for

OUTPUTS :
        Tournament-to-team rows where the team is actually used in the master bracket's games
        @dlgErrorCode - The return code indicating if there was an error

DESCRIPTION : Returns only TTournamentToTeam records whose TTeamKey appears as
              Team1TTeamKey or Team2TTeamKey in the master bracket's TGame rows.
              Used to filter available teams for Fantasy and RandomPick entry creation.
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[usp_TTournamentToTeam_SelectByMasterBracket]
@TournamentKey UNIQUEIDENTIFIER,
@dlgErrorCode int OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @MasterBracketKey UNIQUEIDENTIFIER;

    SELECT @MasterBracketKey = MasterTBracketKey
    FROM TTournament
    WHERE [Key] = @TournamentKey;

    SELECT
        TT.[Key],
        TT.[TTournamentKey],
        TT.[TTeamKey],
        T.[Name] AS TeamName,
        T.[ShortName] AS TeamShortName,
        T.[Icon] AS TeamIcon,
        TT.[Seed],
        TT.[Conference],
        TT.[OverallRecord],
        TT.[ConferenceRecord],
        TT.[FantasyValue],
        TT.[TStamp],
        TT.[DateCreated],
        TT.[CreatedBy],
        TT.[LastUpdatedBy],
        TT.[Source]
    FROM TTournamentToTeam TT
    INNER JOIN TTeam T ON T.[Key] = TT.TTeamKey
    WHERE TT.TTournamentKey = @TournamentKey
      AND TT.TTeamKey IN (
          SELECT Team1TTeamKey FROM TGame WHERE TBracketKey = @MasterBracketKey AND Team1TTeamKey IS NOT NULL
          UNION
          SELECT Team2TTeamKey FROM TGame WHERE TBracketKey = @MasterBracketKey AND Team2TTeamKey IS NOT NULL
      )
    ORDER BY TT.Seed, T.[Name];

    SET @dlgErrorCode = @@ERROR;
END
