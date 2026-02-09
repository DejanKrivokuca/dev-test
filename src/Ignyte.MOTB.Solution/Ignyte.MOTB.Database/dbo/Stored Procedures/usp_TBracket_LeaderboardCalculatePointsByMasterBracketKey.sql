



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
CREATE PROCEDURE [dbo].[usp_TBracket_LeaderboardCalculatePointsByMasterBracketKey]
@MasterBracketKey uniqueidentifier ,
@dlgErrorCode int OUTPUT
AS
BEGIN
-- Tournament data
declare @tournamentKey uniqueidentifier
--declare @tournamentName varchar(100)

set @tournamentKey =  (select top 1 [Key]  FROM [TTournament] as T
where T.MasterTBracketKey = @MasterBracketKey)
--set @tournamentName =  (select top 1 [Name]  FROM [TTournament] as T
--where T.MasterTBracketKey = @MasterBracketKey)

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
declare @TraditionalEntryPoints integer

declare @gameKey uniqueidentifier
declare @leaderboardKey uniqueidentifier
declare @gamePoints integer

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
		set @TraditionalEntryPoints = 0
		-- Set traditional entry points per round to 0, for all rounds
		set @leaderboardKey = (select top 1 [Key] from [TLeaderboardRecord] where [TTraditionalEntryKey] = @TraditionalEntryKey)
		update [TLeaderboardRecordPerRound]
		set [Points] = 0
		where [TLeaderboardRecordKey] = @leaderboardKey 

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
					
					if( @MasterGameWinnerKey = @TraditionalGameWinnerKey )
					begin
						-- select 'Winner!', @TraditionalBracketKey, @TraditionalEntryName, @MasterGameRoundNumber, @MasterGameGameNumber,@MasterGameWinnerKey
						set @gamePoints = POWER(2,@MasterGameRoundNumber-1)
						set @TraditionalEntryPoints = @TraditionalEntryPoints + @gamePoints

						-- Add points to this round record, LeaderboardId and round number
						update [TLeaderboardRecordPerRound]
						set [Points] = [Points] + @gamePoints
						where [TLeaderboardRecordKey] = @leaderboardKey and [Round] = @MasterGameRoundNumber
					end

					FETCH NEXT
					FROM MasterBracketGames_Cursor
					INTO @gameKey
					SET @Inner_loop = @@FETCH_STATUS
				END;

				CLOSE MasterBracketGames_Cursor;

				DEALLOCATE MasterBracketGames_Cursor;

        -- Update points for this customer entry within Leaderboard 
		if( @TraditionalEntryPoints > 0)
			begin
				-- select 'Entry points!', @TraditionalEntryKey, @TraditionalBracketKey, @TraditionalEntryName, @TraditionalEntryPoints
				update [TLeaderboardRecord] 
				set [Points] = @TraditionalEntryPoints
				where [TTraditionalEntryKey] = @TraditionalEntryKey
			end
		else
			begin 
				update [TLeaderboardRecord] 
				set [Points] = 0
				where [TTraditionalEntryKey] = @TraditionalEntryKey
			end

		FETCH NEXT
		FROM TraditionalEntry_Cursor
		INTO @TraditionalEntryKey, @TraditionalBracketKey,@TraditionalEntryName
		SET @Outer_loop = @@FETCH_STATUS
	END;

	CLOSE TraditionalEntry_Cursor;

	DEALLOCATE TraditionalEntry_Cursor;

declare @FantasyEntryKey uniqueidentifier
declare @FantasyEntryName varchar(100)
declare @FantasyGameWinnerKey uniqueidentifier
declare @FantasyEntryPoints integer
declare @FantasyTeamKey uniqueidentifier
declare @FantasyTeam_loop  integer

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
		set @FantasyEntryPoints = 0
		-- Set fantasy entry points per round to 0, for all rounds
		set @leaderboardKey = (select top 1 [Key] from [TLeaderboardRecord] where [TFantasyEntryKey] = @FantasyEntryKey)
		update [TLeaderboardRecordPerRound]
		set [Points] = 0
		where [TLeaderboardRecordKey] = @leaderboardKey 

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

						WHILE @FantasyTeam_loop = 0
						BEGIN
							-- Check if team is winner
							-- Compare master bracket game winner with fantasy team
							set @MasterGameWinnerKey = (SELECT top 1 MG.WinnerTTeamKey FROM [TGame] as MG where MG.[Key] = @gameKey)
							set @MasterGameRoundNumber = (SELECT top 1 MG.RoundNumber FROM [TGame] as MG where MG.[Key] = @gameKey)
							set @MasterGameGameNumber = (SELECT top 1 MG.GameNumber FROM [TGame] as MG where MG.[Key] = @gameKey)

							if( @MasterGameWinnerKey = @FantasyTeamKey )
							begin
								-- select 'Winner!', @FantasyEntryKey, @FantasyEntryName, @MasterGameRoundNumber, @MasterGameGameNumber,@MasterGameWinnerKey
								set @gamePoints = POWER(2,@MasterGameRoundNumber-1)
								set @FantasyEntryPoints = @FantasyEntryPoints + @gamePoints

								-- Add points to this round record, LeaderboardId and round number
								update [TLeaderboardRecordPerRound]
								set [Points] = [Points] + @gamePoints
								where [TLeaderboardRecordKey] = @leaderboardKey and [Round] = @MasterGameRoundNumber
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
		if( @FantasyEntryPoints > 0)
			begin
				-- select 'Entry points!', @FantasyEntryKey, @FantasyEntryName, @FantasyEntryPoints
				update [TLeaderboardRecord] 
				set [Points] = @FantasyEntryPoints
				where [TFantasyEntryKey] = @FantasyEntryKey
			end
		else
			begin 
				update [TLeaderboardRecord] 
				set [Points] = 0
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
declare @RandomPickEntryPoints integer
declare @leaderboardKeyRP uniqueidentifier

----- ********** Random Pick entry points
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
		set @RandomPickEntryPoints = 0
		set @leaderboardKeyRP = (select top 1 [Key] from [TLeaderboardRecord] where [TRandomPickEntryKey] = @RandomPickEntryKey)

		-- Reset per-round points to 0
		update [TLeaderboardRecordPerRound]
		set [Points] = 0
		where [TLeaderboardRecordKey] = @leaderboardKeyRP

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
			set @MasterGameWinnerKey = (SELECT top 1 MG.WinnerTTeamKey FROM [TGame] as MG where MG.[Key] = @gameKey)
			set @MasterGameRoundNumber = (SELECT top 1 MG.RoundNumber FROM [TGame] as MG where MG.[Key] = @gameKey)

			-- Check if the user's picked team won this game
			if( @MasterGameWinnerKey = @RandomPickTeamKey )
			begin
				set @gamePoints = POWER(2, @MasterGameRoundNumber - 1)
				set @RandomPickEntryPoints = @RandomPickEntryPoints + @gamePoints

				update [TLeaderboardRecordPerRound]
				set [Points] = [Points] + @gamePoints
				where [TLeaderboardRecordKey] = @leaderboardKeyRP and [Round] = @MasterGameRoundNumber
			end

			FETCH NEXT
			FROM MasterBracketGames_Cursor
			INTO @gameKey
			SET @Inner_loop = @@FETCH_STATUS
		END;

		CLOSE MasterBracketGames_Cursor;
		DEALLOCATE MasterBracketGames_Cursor;

		-- Update total points
		update [TLeaderboardRecord]
		set [Points] = @RandomPickEntryPoints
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
END