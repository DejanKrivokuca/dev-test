




CREATE PROCEDURE [dbo].[usp_TTournament_Leadearboard]
@tournamentKey uniqueidentifier,
@dlgErrorCode int OUTPUT
AS
BEGIN
	SET NOCOUNT ON

	select top 10 Users.Id as TIdentityUserId, Users.Username, ISNULL(Points.TotalPoints,0) as TotalPoints, @tournamentKey as TournamentKey
	from
		(	
			-- Get all users that created entry for selected tournaments
			select distinct IU.Id, IU.Username
			from TTournament as T
			inner join TOfficialTournamentToGameType OTG on OTG.[TTournamentKey] = T.[Key]
			inner join TLeaderboardRecord LR on LR.[TOfficialTournamentToGameTypeKey] = OTG.[Key]
			inner join TIdentityUser as IU on IU.[Id] = LR.TIdentityUserId
			where T.[Key] = @tournamentKey
		) 
		as Users
		left outer join 
		(
			-- Get sum of points for eash user for entries on selected tournaments
			select A.Username, A.TIdentityUserId, sum(A.Points) as TotalPoints
			from
			(
				select LBR.[Key], LBR.[EntryName], LBR.Username, LBR.TIdentityUserId, LBR.Points
				from TTournament T  
				inner join TGroupToTournament GT  on GT.[TTournamentKey] = T.[Key]
				inner join TTraditionalEntry TE on TE.[TGroupToTournamentKey] = GT.[Key]
				inner join TLeaderboardRecord LBR on LBR.TTraditionalEntryKey = TE.[Key]
				where T.[Key] = @tournamentKey
				union
				select LBR.[Key], LBR.[EntryName],LBR.Username, LBR.TIdentityUserId,LBR.Points
				from TTournament T  
				inner join TGroupToTournament GT  on GT.[TTournamentKey] = T.[Key]
				inner join TFantasyEntry FE on FE.[TGroupToTournamentKey] = GT.[Key]
				inner join TLeaderboardRecord LBR on LBR.TFantasyEntryKey = FE.[Key]
				where T.[Key] = @tournamentKey
			) as A
			group by A.Username, A.TIdentityUserId
		)   
		as Points on Users.Id = Points.TIdentityUserId
	order by TotalPoints desc

	-- Get the Error Code for the statment just executed
	SET @dlgErrorCode = @@ERROR
END