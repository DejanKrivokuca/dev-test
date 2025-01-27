CREATE PROCEDURE [dbo].[usp_TGroup_Leadearboard_Statistic]
@groupKey uniqueidentifier,
@dlgErrorCode int OUTPUT
AS
BEGIN
	SET NOCOUNT ON

	declare @totalPointsTraditionalEntry int
	declare @totalPointsFantasyEntry int
	declare @totalPoints int
	declare @players int

	set @totalPointsTraditionalEntry = (select sum(LBR.Points)
						from TLeaderboardRecord LBR
						inner join TTraditionalEntry TE on TE.[Key] = LBR.TTraditionalEntryKey 
						inner join TGroupToTournament GT  on GT.[Key] = TE.TGroupToTournamentKey
						inner join TGroup G  on G.[Key] = GT.TGroupKey
						where G.[Key] = @groupKey)

	set @totalPointsFantasyEntry = (select sum(LBR.Points)
						from TLeaderboardRecord LBR
						inner join TFantasyEntry FE on FE.[Key] = LBR.TFantasyEntryKey
						inner join TGroupToTournament GT  on GT.[Key] = FE.TGroupToTournamentKey
						inner join TGroup G  on G.[Key] = GT.TGroupKey
						where G.[Key] = @groupKey)

	set @players = (select count(*)
							from TGroupToUser GU
							where GU.TGroupKey = @groupKey)

	if( @totalPointsTraditionalEntry is null )
	begin
		set @totalPointsTraditionalEntry = 0
	end

	if( @totalPointsFantasyEntry is null )
	begin
		set @totalPointsFantasyEntry = 0
	end

	set @totalPoints = @totalPointsTraditionalEntry + @totalPointsFantasyEntry

	if( @players is null )
	begin
		set @players = 0
	end

    select @totalPoints as TotalPoints, @players as Players

	-- Get the Error Code for the statment just executed
	SET @dlgErrorCode = @@ERROR
END