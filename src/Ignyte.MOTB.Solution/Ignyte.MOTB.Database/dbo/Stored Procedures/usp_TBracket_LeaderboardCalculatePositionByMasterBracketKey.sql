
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
CREATE PROCEDURE [dbo].[usp_TBracket_LeaderboardCalculatePositionByMasterBracketKey]
@MasterBracketKey uniqueidentifier ,
@dlgErrorCode int OUTPUT
AS
BEGIN
-- Tournament parameters
declare @tournamentKey uniqueidentifier

set @tournamentKey =  (select top 1 [Key]  FROM [TTournament] as T
where T.MasterTBracketKey = @MasterBracketKey)

-- Loop
declare @Outer_loop integer

-- Cursor values
declare @LeaderboardKey uniqueidentifier
declare @TraditionalEntryKey uniqueidentifier
declare @FantasyEntryKey uniqueidentifier
declare @Position integer

----- **********  Cutomer Bracket cursor
	-- Traditional
	DECLARE TraditionalLeaderboardBrackets_Cursor CURSOR
	FOR
	SELECT LB.[Key], LB.TTraditionalEntryKey, ROW_NUMBER() OVER(ORDER BY (SELECT LB.Points) DESC)
	FROM [TLeaderboardRecord] as LB
	where LB.TTraditionalEntryKey in (
		SELECT TE.[Key]
		FROM [TTraditionalEntry] as TE
		where TE.TGroupToTournamentKey in  (SELECT GT.[Key]  FROM [TGroupToTournament]  as GT where GT.TTournamentKey = @tournamentKey)
	)

	OPEN TraditionalLeaderboardBrackets_Cursor;
	FETCH NEXT
	FROM TraditionalLeaderboardBrackets_Cursor
	INTO @LeaderboardKey, @TraditionalEntryKey, @Position

	SET @Outer_loop = @@FETCH_STATUS

	WHILE @Outer_loop = 0
	BEGIN
		-- Update position
		update [TLeaderboardRecord] 
		set [Position] = @Position
		where [Key] = @LeaderboardKey and [TTraditionalEntryKey] = @TraditionalEntryKey

		FETCH NEXT
		FROM TraditionalLeaderboardBrackets_Cursor
		INTO @LeaderboardKey, @TraditionalEntryKey, @Position
		SET @Outer_loop = @@FETCH_STATUS
	END;

	CLOSE TraditionalLeaderboardBrackets_Cursor;

	DEALLOCATE TraditionalLeaderboardBrackets_Cursor;

	-- Fantasy
	DECLARE FantasyLeaderboardBrackets_Cursor CURSOR
	FOR
	SELECT LB.[Key], LB.TFantasyEntryKey, ROW_NUMBER() OVER(ORDER BY (SELECT LB.Points) DESC)
	FROM [TLeaderboardRecord] as LB
	where LB.TFantasyEntryKey in (
		SELECT FE.[Key]
		FROM [TFantasyEntry] as FE
		where FE.TGroupToTournamentKey in  (SELECT GT.[Key]  FROM [TGroupToTournament]  as GT where GT.TTournamentKey = @tournamentKey)
	)

	OPEN FantasyLeaderboardBrackets_Cursor;
	FETCH NEXT
	FROM FantasyLeaderboardBrackets_Cursor
	INTO @LeaderboardKey, @FantasyEntryKey, @Position

	SET @Outer_loop = @@FETCH_STATUS

	WHILE @Outer_loop = 0
	BEGIN
		-- Update position
		update [TLeaderboardRecord] 
		set [Position] = @Position
		where [Key] = @LeaderboardKey and [TFantasyEntryKey] = @FantasyEntryKey

		FETCH NEXT
		FROM FantasyLeaderboardBrackets_Cursor
		INTO @LeaderboardKey, @FantasyEntryKey, @Position
		SET @Outer_loop = @@FETCH_STATUS
	END;

	CLOSE FantasyLeaderboardBrackets_Cursor;

	DEALLOCATE FantasyLeaderboardBrackets_Cursor;

	-- Random Pick
	declare @RandomPickEntryKey uniqueidentifier

	DECLARE RandomPickLeaderboardBrackets_Cursor CURSOR
	FOR
	SELECT LB.[Key], LB.TRandomPickEntryKey, ROW_NUMBER() OVER(ORDER BY (SELECT LB.Points) DESC)
	FROM [TLeaderboardRecord] as LB
	where LB.TRandomPickEntryKey in (
		SELECT RPE.[Key]
		FROM [TRandomPickEntry] as RPE
		where RPE.TGroupToTournamentKey in (SELECT GT.[Key] FROM [TGroupToTournament] as GT where GT.TTournamentKey = @tournamentKey)
	)

	OPEN RandomPickLeaderboardBrackets_Cursor;
	FETCH NEXT
	FROM RandomPickLeaderboardBrackets_Cursor
	INTO @LeaderboardKey, @RandomPickEntryKey, @Position

	SET @Outer_loop = @@FETCH_STATUS

	WHILE @Outer_loop = 0
	BEGIN
		update [TLeaderboardRecord]
		set [Position] = @Position
		where [Key] = @LeaderboardKey and [TRandomPickEntryKey] = @RandomPickEntryKey

		FETCH NEXT
		FROM RandomPickLeaderboardBrackets_Cursor
		INTO @LeaderboardKey, @RandomPickEntryKey, @Position
		SET @Outer_loop = @@FETCH_STATUS
	END;

	CLOSE RandomPickLeaderboardBrackets_Cursor;

	DEALLOCATE RandomPickLeaderboardBrackets_Cursor;

-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR
END