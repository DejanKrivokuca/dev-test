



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
	order by G.DateLastUpdated desc

	-- Get the Error Code for the statment just executed
	SET @dlgErrorCode = @@ERROR
END