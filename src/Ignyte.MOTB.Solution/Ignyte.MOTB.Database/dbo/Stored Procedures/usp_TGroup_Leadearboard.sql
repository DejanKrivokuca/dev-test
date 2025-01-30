


CREATE PROCEDURE [dbo].[usp_TGroup_Leadearboard]
@groupKey uniqueidentifier,
@dlgErrorCode int OUTPUT
AS
BEGIN
	SET NOCOUNT ON

	select top 10 Users.Id as TIdentityUserId, Users.Username, ISNULL(Points.TotalPoints,0) as TotalPoints, @groupKey as GroupKey
	from
	(	
		select IU.Id, IU.Username 
		from TGroup as G
		inner join TGroupToUser as GU on GU.[TGroupKey] = G.[Key]
		inner join TIdentityUser as IU on IU.[Id] = GU.[TIdentityUserId]
		where G.[Key] = @groupKey
	) 
	as Users
	left outer join 
	(
		select A.Username, A.TIdentityUserId, sum(A.Points) as TotalPoints
		from
		(
			select LBR.[Key], LBR.[EntryName], LBR.Username, LBR.TIdentityUserId, LBR.Points
			from TGroup G  
			inner join TGroupToTournament GT  on GT.[TGroupKey] = G.[Key]
			inner join TGameType GTY  on GTY.[Key] = GT.[TGameTypeKey]
			inner join TTournament T  on T.[Key] = GT.[TTournamentKey]
			inner join TTraditionalEntry TE on TE.[TGroupToTournamentKey] = GT.[Key]
			inner join TLeaderboardRecord LBR on LBR.TTraditionalEntryKey = TE.[Key]
			where G.[Key] = @groupKey
			union
			select LBR.[Key], LBR.[EntryName],LBR.Username, LBR.TIdentityUserId,LBR.Points
			from TGroup G  
			inner join TGroupToTournament GT  on GT.[TGroupKey] = G.[Key]
			inner join TGameType GTY  on GTY.[Key] = GT.[TGameTypeKey]
			inner join TTournament T  on T.[Key] = GT.[TTournamentKey]
			inner join TFantasyEntry FE on FE.[TGroupToTournamentKey] = GT.[Key]
			inner join TLeaderboardRecord LBR on LBR.TFantasyEntryKey = FE.[Key]
			where G.[Key] = @groupKey
		) as A
		group by A.Username, A.TIdentityUserId
	)   
	as Points on Users.Id = Points.TIdentityUserId
	order by TotalPoints desc

	-- Get the Error Code for the statment just executed
	SET @dlgErrorCode = @@ERROR
END