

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
CREATE PROCEDURE [dbo].[usp_TBracket_LeaderboardCalculatePossiblePointsByMasterBracketKey]
@MasterBracketKey uniqueidentifier ,
@dlgErrorCode int OUTPUT
AS
SET NOCOUNT ON
-- Tournament data
declare @tournamentKey uniqueidentifier

set @tournamentKey =  (select top 1 [Key]  FROM [TTournament] as T
where T.MasterTBracketKey = @MasterBracketKey)

-- Leaderboard entris loop
declare @Outer_loop integer
declare @Inner_loop  integer
declare @MasterGameWinnerKey uniqueidentifier
declare @MasterGameRoundNumber integer
declare @MasterGameGameNumber integer

declare @TraditionalBracketKey uniqueidentifier
declare @TraditionalEntryKey uniqueidentifier
declare @TraditionalEntryName varchar(100)
declare @TraditionalGameWinnerKey uniqueidentifier
declare @TraditionalPossiblePoints integer

declare @gameKey uniqueidentifier
declare @isPossibleWinner bit 

----- **********  Traditional entry points
	DECLARE TraditionalEntry_Cursor CURSOR
	FOR
	SELECT TE.[Key], TE.TBracketKey, TE.[Name]
	FROM [TTraditionalEntry] as TE
	where TE.TGroupToTournamentKey in  (SELECT GT.[Key]  FROM [TGroupToTournament]  as GT where GT.TTournamentKey = @tournamentKey)

	OPEN TraditionalEntry_Cursor;
	FETCH NEXT
	FROM TraditionalEntry_Cursor
	INTO @TraditionalEntryKey, @TraditionalBracketKey, @TraditionalEntryName

	SET @Outer_loop = @@FETCH_STATUS

	WHILE @Outer_loop = 0
	BEGIN
		set @TraditionalPossiblePoints = 0

		----- ********** Master bracket games cursor
				DECLARE MasterBracketGames_Cursor CURSOR
				FOR
				SELECT MBG.[Key] FROM [TGame] as MBG
				where MBG.TBracketKey = @masterBracketKey
				order by MBG.RoundNumber asc, MBG.GameNumber asc

				OPEN MasterBracketGames_Cursor;
				FETCH NEXT
				FROM MasterBracketGames_Cursor
				INTO @gameKey

				SET @Inner_loop = @@FETCH_STATUS

				WHILE @Inner_loop = 0
				BEGIN
					-- Compare customer bracket game winner with master bracket game winner
					set @MasterGameWinnerKey = (SELECT top 1 MG.WinnerTTeamKey FROM [TGame] as MG where MG.[Key] = @gameKey)
					set @MasterGameRoundNumber = (SELECT top 1 MG.RoundNumber FROM [TGame] as MG where MG.[Key] = @gameKey)
					set @MasterGameGameNumber = (SELECT top 1 MG.GameNumber FROM [TGame] as MG where MG.[Key] = @gameKey)

					set @TraditionalGameWinnerKey = (	SELECT top 1 CG.WinnerTTeamKey 
													FROM [TGame] as CG 
													where CG.[TBracketKey] = @TraditionalBracketKey
													and CG.RoundNumber = @MasterGameRoundNumber
													and CG.GameNumber = @MasterGameGameNumber
													)
					if( @MasterGameWinnerKey is null )
					begin
					    -- Can customer winner team be winner of this game?
						-- Find all possible winners from master bracket
						-- Check if customer winner team is within possible winners
						exec usp_TBracket_LeaderboardCalculatePotentialGameWinners @gameKey, @TraditionalGameWinnerKey, @isPossibleWinner output
						
						if( @isPossibleWinner = 1  )
						begin
							--select 'Possible winner!', @TraditionalBracketKey, @TraditionalEntryName, @TraditionalGameWinnerKey, @MasterGameRoundNumber, @MasterGameGameNumber,@MasterGameWinnerKey
							set @TraditionalPossiblePoints = @TraditionalPossiblePoints + POWER(2,@MasterGameRoundNumber-1) 
						end 
					end

					FETCH NEXT
					FROM MasterBracketGames_Cursor
					INTO @gameKey
					SET @Inner_loop = @@FETCH_STATUS
				END;

				CLOSE MasterBracketGames_Cursor;

				DEALLOCATE MasterBracketGames_Cursor;

        -- Update points for this customer entry within Leaderboard 
		if( @TraditionalPossiblePoints > 0)
			begin
				-- select 'Traditional Entry possible points!', @TraditionalEntryKey, @TraditionalBracketKey, @TraditionalEntryName, @TraditionalPossiblePoints
				update [TLeaderboardRecord] 
				set [PossiblePoints] = @TraditionalPossiblePoints
				where [TTraditionalEntryKey] = @TraditionalEntryKey
			end
		else
			begin 
				update [TLeaderboardRecord] 
				set [PossiblePoints] = 0
				where [TTraditionalEntryKey] = @TraditionalEntryKey
			end

		FETCH NEXT
		FROM TraditionalEntry_Cursor
		INTO @TraditionalEntryKey, @TraditionalBracketKey,@TraditionalEntryName
		SET @Outer_loop = @@FETCH_STATUS
	END;

	CLOSE TraditionalEntry_Cursor;

	DEALLOCATE TraditionalEntry_Cursor;

-- declare @FantasyBracketKey uniqueidentifier
declare @FantasyEntryKey uniqueidentifier
declare @FantasyEntryName varchar(100)
declare @FantasyGameWinnerKey uniqueidentifier
declare @FantasyPossiblePoints integer
declare @FantasyTeamKey uniqueidentifier
declare @FantasyTeam_loop  integer
declare @FantasyTeam_loopExit  bit

----- **********  Fantasy entry points
	DECLARE FantasyEntry_Cursor CURSOR
	FOR
	SELECT FE.[Key], FE.[Name]
	FROM [TFantasyEntry] as FE
	where FE.TGroupToTournamentKey in  (SELECT GT.[Key]  FROM [TGroupToTournament]  as GT where GT.TTournamentKey = @tournamentKey)

	OPEN FantasyEntry_Cursor;
	FETCH NEXT
	FROM FantasyEntry_Cursor
	INTO @FantasyEntryKey, @FantasyEntryName

	SET @Outer_loop = @@FETCH_STATUS

	WHILE @Outer_loop = 0
	BEGIN
		set @FantasyPossiblePoints = 0

		----- ********** Master bracket games cursor
				DECLARE MasterBracketGames_Cursor CURSOR
				FOR
				SELECT MBG.[Key] FROM [TGame] as MBG
				where MBG.TBracketKey = @masterBracketKey
				order by MBG.RoundNumber asc, MBG.GameNumber asc

				OPEN MasterBracketGames_Cursor;
				FETCH NEXT
				FROM MasterBracketGames_Cursor
				INTO @gameKey

				SET @Inner_loop = @@FETCH_STATUS

				WHILE @Inner_loop = 0
				BEGIN
				    -- Fantasy entry teams cursor
						DECLARE FantasyTeams_Cursor CURSOR
						FOR
						SELECT FDT.TTeamKey FROM [TFantasyDraftedTeam] as FDT
						where FDT.TFantasyEntryKey = @FantasyEntryKey

						OPEN FantasyTeams_Cursor;
						FETCH NEXT
						FROM FantasyTeams_Cursor
						INTO @FantasyTeamKey

						SET @FantasyTeam_loop = @@FETCH_STATUS
						SET @FantasyTeam_loopExit = 0

						WHILE (@FantasyTeam_loop = 0) AND (@FantasyTeam_loopExit = 0)
						BEGIN
							-- Check if team is winner
							-- Compare master bracket game winner with fantasy team
							set @MasterGameWinnerKey = (SELECT top 1 MG.WinnerTTeamKey FROM [TGame] as MG where MG.[Key] = @gameKey)
							set @MasterGameRoundNumber = (SELECT top 1 MG.RoundNumber FROM [TGame] as MG where MG.[Key] = @gameKey)
							set @MasterGameGameNumber = (SELECT top 1 MG.GameNumber FROM [TGame] as MG where MG.[Key] = @gameKey)

							-- Can not win points for same game twice!!!
							if( @MasterGameWinnerKey is null )
							begin
								-- Can customer fantasy team be winner of this game?
								-- Find all possible winners from master bracket
								-- Check if customer winner team is within possible winners
								exec usp_TBracket_LeaderboardCalculatePotentialGameWinners @gameKey, @FantasyTeamKey, @isPossibleWinner output
						
								if( @isPossibleWinner = 1  )
								begin
									--select 'Winner!', @FantasyEntryKey, @FantasyEntryName, @MasterGameRoundNumber, @MasterGameGameNumber,@MasterGameWinnerKey
									set @FantasyPossiblePoints = @FantasyPossiblePoints + POWER(2,@MasterGameRoundNumber-1)
									-- Can not win points for same game twice!!!
									set @FantasyTeam_loopExit = 1
								end 
							end

							FETCH NEXT
							FROM FantasyTeams_Cursor
							INTO @FantasyTeamKey
							SET @FantasyTeam_loop = @@FETCH_STATUS
						END;

						CLOSE FantasyTeams_Cursor;

						DEALLOCATE FantasyTeams_Cursor;
					
					FETCH NEXT
					FROM MasterBracketGames_Cursor
					INTO @gameKey
					SET @Inner_loop = @@FETCH_STATUS
				END;

				CLOSE MasterBracketGames_Cursor;

				DEALLOCATE MasterBracketGames_Cursor;

        -- Update points for this customer entry within Leaderboard 
		if( @FantasyPossiblePoints > 0)
			begin
				-- select 'Fanatasy Entry possible points!', @FantasyEntryKey, @FantasyEntryName, @FantasyPossiblePoints
				update [TLeaderboardRecord] 
				set [PossiblePoints] = @FantasyPossiblePoints
				where [TFantasyEntryKey] = @FantasyEntryKey
			end
		else
			begin 
				update [TLeaderboardRecord] 
				set [PossiblePoints] = 0
				where [TFantasyEntryKey] = @FantasyEntryKey
			end

		FETCH NEXT
		FROM FantasyEntry_Cursor
		INTO @FantasyEntryKey, @FantasyEntryName
		SET @Outer_loop = @@FETCH_STATUS
	END;

	CLOSE FantasyEntry_Cursor;

	DEALLOCATE FantasyEntry_Cursor;

declare @RandomPickEntryKey uniqueidentifier
declare @RandomPickEntryName varchar(100)
declare @RandomPickTeamKey uniqueidentifier
declare @RandomPickPossiblePoints integer
declare @leaderboardKeyRP uniqueidentifier

----- ********** Random Pick entry possible points
	DECLARE RandomPickEntry_Cursor CURSOR
	FOR
	SELECT RPE.[Key], RPE.[Name], RPE.TTeamKey
	FROM [TRandomPickEntry] as RPE
	where RPE.TGroupToTournamentKey in (SELECT GT.[Key] FROM [TGroupToTournament] as GT where GT.TTournamentKey = @tournamentKey)

	OPEN RandomPickEntry_Cursor;
	FETCH NEXT
	FROM RandomPickEntry_Cursor
	INTO @RandomPickEntryKey, @RandomPickEntryName, @RandomPickTeamKey

	SET @Outer_loop = @@FETCH_STATUS

	WHILE @Outer_loop = 0
	BEGIN
		set @RandomPickPossiblePoints = 0

		DECLARE MasterBracketGames_Cursor CURSOR
		FOR
		SELECT MBG.[Key] FROM [TGame] as MBG
		where MBG.TBracketKey = @masterBracketKey
		order by MBG.RoundNumber asc, MBG.GameNumber asc

		OPEN MasterBracketGames_Cursor;
		FETCH NEXT
		FROM MasterBracketGames_Cursor
		INTO @gameKey

		SET @Inner_loop = @@FETCH_STATUS

		WHILE @Inner_loop = 0
		BEGIN
			set @MasterGameWinnerKey = (SELECT top 1 MG.WinnerTTeamKey FROM [TGame] as MG where MG.[Key] = @gameKey)
			set @MasterGameRoundNumber = (SELECT top 1 MG.RoundNumber FROM [TGame] as MG where MG.[Key] = @gameKey)

			if( @MasterGameWinnerKey is null )
			begin
				exec usp_TBracket_LeaderboardCalculatePotentialGameWinners @gameKey, @RandomPickTeamKey, @isPossibleWinner output

				if( @isPossibleWinner = 1 )
				begin
					set @RandomPickPossiblePoints = @RandomPickPossiblePoints + POWER(2, @MasterGameRoundNumber - 1)
				end
			end

			FETCH NEXT
			FROM MasterBracketGames_Cursor
			INTO @gameKey
			SET @Inner_loop = @@FETCH_STATUS
		END;

		CLOSE MasterBracketGames_Cursor;
		DEALLOCATE MasterBracketGames_Cursor;

		update [TLeaderboardRecord]
		set [PossiblePoints] = @RandomPickPossiblePoints
		where [TRandomPickEntryKey] = @RandomPickEntryKey

		FETCH NEXT
		FROM RandomPickEntry_Cursor
		INTO @RandomPickEntryKey, @RandomPickEntryName, @RandomPickTeamKey
		SET @Outer_loop = @@FETCH_STATUS
	END;

	CLOSE RandomPickEntry_Cursor;
	DEALLOCATE RandomPickEntry_Cursor;

-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR