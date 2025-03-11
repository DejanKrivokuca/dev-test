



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
CREATE PROCEDURE [dbo].[usp_TBracket_LeaderboardCalculationByMasterBracketKey]
@masterBracketKey uniqueidentifier ,
@dlgErrorCode int OUTPUT
AS
BEGIN
	SET NOCOUNT ON

	-- Create missing Leaderboard rows
	declare @dlgErrorCodeCreateMissingEntries int
	exec usp_TBracket_LeaderboardCalculateAndCreateMissingEntriesByMasterBracketKey @masterBracketKey, @dlgErrorCodeCreateMissingEntries

	-- Create missing Leaderboard per round rows
	declare @dlgErrorCodeCreateMissingPerRoundEntries int
	exec usp_TBracket_LeaderboardPerRoundCalculateAndCreateMissingEntriesByMasterBracketKey @masterBracketKey, @dlgErrorCodeCreateMissingPerRoundEntries 

	-- Calculate points
	declare @dlgErrorCodeCalculatePoints int
	exec usp_TBracket_LeaderboardCalculatePointsByMasterBracketKey @masterBracketKey, @dlgErrorCodeCalculatePoints

	-- Calculate position
	declare @dlgErrorCodeCalculatePosition int
	exec usp_TBracket_LeaderboardCalculatePositionByMasterBracketKey @masterBracketKey, @dlgErrorCodeCalculatePosition

	-- Calculate possible points
	declare @dlgErrorCodeCalculatePossiblePoints int
	exec usp_TBracket_LeaderboardCalculatePossiblePointsByMasterBracketKey @masterBracketKey, @dlgErrorCodeCalculatePossiblePoints

	-- Get the Error Code for the statment just executed
	SET @dlgErrorCode = @dlgErrorCodeCreateMissingEntries + @dlgErrorCodeCreateMissingPerRoundEntries + @dlgErrorCodeCalculatePoints + @dlgErrorCodeCalculatePosition + @dlgErrorCodeCalculatePossiblePoints
END