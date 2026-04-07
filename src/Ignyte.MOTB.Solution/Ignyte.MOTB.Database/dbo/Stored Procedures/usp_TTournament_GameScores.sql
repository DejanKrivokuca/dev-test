



CREATE PROCEDURE [dbo].[usp_TTournament_GameScores]
@tournamentKey uniqueidentifier,
@dlgErrorCode int OUTPUT
AS
BEGIN
	SET NOCOUNT ON

	SELECT G.[Key], G.DateLastUpdated, T1.[Name] as Team1Name, G.Team1Score, T2.[Name] as Team2Name, G.Team2Score, T.[Key] as TournamentKey, T.[Name] as TournamentName
	FROM [TGame] G
	inner join [TTournament] T on G.[TBracketKey] = T.[MasterTBracketKey]
	left outer join [TTeam] T1 on G.Team1TTeamKey = T1.[Key]
	left outer join [TTeam] T2 on G.Team2TTeamKey = T2.[Key]
	where G.TBracketKey in ( select T.MasterTBracketKey from TTournament T) 
	and G.Team1TTeamKey is not null
	and G.Team2TTeamKey is not null
	and (G.Team1Score > 0 or G.Team2Score > 0)
	and T.[Key] = @tournamentKey
	and G.RoundNumber = (
		SELECT MAX(G2.RoundNumber)
		FROM [TGame] G2
		INNER JOIN [TTournament] T2x ON G2.[TBracketKey] = T2x.[MasterTBracketKey]
		WHERE T2x.[Key] = @tournamentKey
		AND G2.Team1TTeamKey IS NOT NULL
		AND G2.Team2TTeamKey IS NOT NULL
		AND (G2.Team1Score > 0 OR G2.Team2Score > 0)
	)
	order by G.DateLastUpdated DESC

	-- Get the Error Code for the statment just executed
	SET @dlgErrorCode = @@ERROR
END