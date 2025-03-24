






/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : usp_TBracket_PointsCaluculationByPrimaryKey
						
AUTHOR	:	Jecmenic Igor
DATE	:	14/01/2025 2:49:18 PM

INPUTS	: 
		@Key uniqueidentifier 

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : Recalculate all points for master bracket key
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[usp_TBracket_LeaderboardPerRoundCalculateAndCreateMissingEntriesByMasterBracketKey]
@masterBracketKey uniqueidentifier ,
@dlgErrorCode int OUTPUT
AS
begin
	declare @tournamentKey uniqueidentifier
	declare @tournamentName varchar(100)
	declare @numberOfRounds integer
	declare @numberOfTeams integer

	-- entries for master bracket
	set @tournamentKey =  (select top 1 [Key]  FROM [TTournament] as T
	where T.MasterTBracketKey = @masterBracketKey)
	set @tournamentName =  (select top 1 [Name]  FROM [TTournament] as T
	where T.MasterTBracketKey = @masterBracketKey)

	-- Size is currenlty 12 or 64
	--  
	set @numberOfTeams = (select top 1 [Size] from [TBracketSize] where [Key] in
	(select top 1 [TBracketSizeKey]  FROM [TTournament] as T
	where T.MasterTBracketKey = @masterBracketKey))
	
	set @numberOfRounds = CEILING(log(@numberOfTeams)/log(2))

	--PRINT @numberOfRounds

	-- ***** Leaderboard entries
	declare @Outer_loop integer
	declare @Inner_loop  integer
	declare @LeaderboardKey uniqueidentifier
	declare @leaderboardPerRoundExists integer

	DECLARE Leaderboard_Cursor CURSOR
	FOR
	SELECT LR.[Key]
	FROM [TLeaderboardRecord] as LR
	inner join [TOfficialTournamentToGameType] as OTTGT on LR.[TOfficialTournamentToGameTypeKey] = OTTGT.[Key]
	where OTTGT.TTournamentKey = @tournamentKey

	OPEN Leaderboard_Cursor;
	FETCH NEXT
	FROM Leaderboard_Cursor
	INTO @LeaderboardKey

	SET @Outer_loop = @@FETCH_STATUS

	WHILE @Outer_loop = 0
	BEGIN

	-- do the work
		DECLARE @roundCounter INT 
		SET @roundCounter=1
		WHILE ( @roundCounter <= @numberOfRounds)
		BEGIN
		    -- check if record for selected leaderboard key and round number exists
			set @leaderboardPerRoundExists = (	select count(*) 
												from [TLeaderboardRecordPerRound] as LRPR
												where LRPR.[TLeaderboardRecordKey] = @LeaderboardKey and LRPR.[Round] = @roundCounter )

			if( @leaderboardPerRoundExists = 0 )
			begin
				INSERT INTO [TLeaderboardRecordPerRound]
						   ([TLeaderboardRecordKey]
						   ,[Round]
						   ,[Points]
						   ,[Position]
						   ,[PossiblePoints]
						   ,[DateLastUpdated]
						   ,[TStamp]
						   ,[DateCreated]
						   ,[CreatedBy]
						   ,[LastUpdatedBy]
						   ,[Source])
					 VALUES
						   (@LeaderboardKey
						   ,@roundCounter
						   ,0
						   ,0
						   ,0
						   ,GETDATE()
						   ,GETDATE()
						   ,GETDATE()
						   ,'admin'
						   ,null
						   ,'SQL Script')
			end
			--PRINT 'Leaderboard '+ CONVERT(nvarchar(36),@LeaderboardKey) + ' the counter value is = ' + CONVERT(VARCHAR,@roundCounter)
			SET @roundCounter  = @roundCounter  + 1
		END

	FETCH NEXT
		FROM Leaderboard_Cursor
		INTO @LeaderboardKey
		SET @Outer_loop = @@FETCH_STATUS
	END;

	CLOSE Leaderboard_Cursor;

	DEALLOCATE Leaderboard_Cursor;

	-- Get the Error Code for the statment just executed
	SET @dlgErrorCode = @@ERROR
end