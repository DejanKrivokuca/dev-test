


/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : usp_TBracket_PointsCaluculationByPrimaryKey
						
AUTHOR	:	Jecmenic Igor
DATE	:	16/01/2025 2:49:18 PM

INPUTS	: 
		@Key uniqueidentifier 

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : Recalculate all points for master bracket key
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[usp_TBracket_LeaderboardCalculatePotentialGameWinners]
@gameKey uniqueidentifier,
@customerGameWinnerKey uniqueidentifier,
@isPossibleWinner bit OUTPUT
--,@errorCode int OUTPUT
AS
BEGIN
	SET NOCOUNT ON
	declare @tablePotentialGameWinners table ( TeamKey uniqueidentifier null, PreviousGameKey uniqueidentifier null);
	declare @team1Key uniqueidentifier 
	declare @team2Key uniqueidentifier 
	declare @team1PreviousGameKey uniqueidentifier
	declare @team2PreviousGameKey uniqueidentifier
	declare @previousGameKey uniqueidentifier

	set @team1Key = (select Team1TTeamKey from TGame where [Key] = @gameKey)
	set @team2Key = (select Team2TTeamKey from TGame where [Key] = @gameKey)
	set @team1PreviousGameKey = (select Team1PreviousTGameKey from TGame where [Key] = @gameKey)
	set @team2PreviousGameKey = (select Team2PreviousTGameKey from TGame where [Key] = @gameKey)

	insert into @tablePotentialGameWinners values ( @team1Key, @team1PreviousGameKey)
	insert into @tablePotentialGameWinners values ( @team2Key, @team2PreviousGameKey)

	-- Early exit: if no teams and no previous games exist, there's nothing to traverse
	IF NOT EXISTS (SELECT 1 FROM @tablePotentialGameWinners WHERE TeamKey IS NOT NULL OR PreviousGameKey IS NOT NULL)
	BEGIN
		SET @isPossibleWinner = 0
		RETURN
	END

	while (select count(*) from @tablePotentialGameWinners where TeamKey is null) > 0
	begin
		set @previousGameKey =  (select top 1 PreviousGameKey from @tablePotentialGameWinners where TeamKey is null)
		--print @previousGameKey
	  
		set @team1Key = (select Team1TTeamKey from TGame where [Key] = @previousGameKey)
		set @team2Key = (select Team2TTeamKey from TGame where [Key] = @previousGameKey)
		set @team1PreviousGameKey = (select Team1PreviousTGameKey from TGame where [Key] = @previousGameKey)
		set @team2PreviousGameKey = (select Team2PreviousTGameKey from TGame where [Key] = @previousGameKey)
		insert into @tablePotentialGameWinners values ( @team1Key, @team1PreviousGameKey)
		insert into @tablePotentialGameWinners values ( @team2Key, @team2PreviousGameKey)

		delete @tablePotentialGameWinners where PreviousGameKey = @previousGameKey
			OR (PreviousGameKey IS NULL AND TeamKey IS NULL)
	end

	if( (select count(*) from @tablePotentialGameWinners where TeamKey = @customerGameWinnerKey) > 0)
	begin
		--print 'Possible winner is found'
		set @isPossibleWinner = 1
    end
	else
	begin
		set @isPossibleWinner = 0
	end

	-- Get the Error Code for the statment just executed
	-- SET @errorCode = @@ERROR
END