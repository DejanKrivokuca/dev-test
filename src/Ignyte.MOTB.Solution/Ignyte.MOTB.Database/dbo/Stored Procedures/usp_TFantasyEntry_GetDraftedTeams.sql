/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : usp_TFantasyEntry_GetDraftedTeams

AUTHOR	:	Claude
DATE	:	2026-02-09 09:00:00

INPUTS	:
		@FantasyEntryKey (UNIQUEIDENTIFIER)

OUTPUTS	:
		All drafted teams regardless of master bracket results
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will return all drafted teams for a Fantasy entry
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[usp_TFantasyEntry_GetDraftedTeams]
@FantasyEntryKey UNIQUEIDENTIFIER,
@dlgErrorCode int OUTPUT
AS
BEGIN
	SET NOCOUNT ON;

	SELECT t.[Key] AS TeamKey, t.[Name] AS TeamName
	FROM TFantasyDraftedTeam fdt
	JOIN TTeam t ON t.[Key] = fdt.TTeamKey
	WHERE fdt.TFantasyEntryKey = @FantasyEntryKey
	ORDER BY t.[Name];

	-- Get the Error Code for the statement just executed
	SET @dlgErrorCode = @@ERROR
END
