/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : usp_TRandomPickEntry_GetPickedTeam

AUTHOR	:	Claude
DATE	:	2026-02-09 09:00:00

INPUTS	:
		@RandomPickEntryKey (UNIQUEIDENTIFIER)

OUTPUTS	:
		The picked team regardless of master bracket results
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will return the picked team for a RandomPick entry
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[usp_TRandomPickEntry_GetPickedTeam]
@RandomPickEntryKey UNIQUEIDENTIFIER,
@dlgErrorCode int OUTPUT
AS
BEGIN
	SET NOCOUNT ON;

	SELECT t.[Key] AS TeamKey, t.[Name] AS TeamName
	FROM TRandomPickEntry RPE
	JOIN TTeam t ON t.[Key] = RPE.TTeamKey
	WHERE RPE.[Key] = @RandomPickEntryKey
	  AND RPE.TTeamKey IS NOT NULL;

	-- Get the Error Code for the statement just executed
	SET @dlgErrorCode = @@ERROR
END
