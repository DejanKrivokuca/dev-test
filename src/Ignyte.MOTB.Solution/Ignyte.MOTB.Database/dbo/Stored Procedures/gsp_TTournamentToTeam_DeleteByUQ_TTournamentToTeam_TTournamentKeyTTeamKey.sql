/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TTournamentToTeam_DeleteByUQ_TTournamentToTeam_TTournamentKeyTTeamKey
						
AUTHOR	:	Ignyte Software Inc © 2011 (DLG 5.0.0.8)
DATE	:	8/12/2024 2:32:17 PM

INPUTS	: 
		@TTeamKey uniqueidentifier 
		@TTournamentKey uniqueidentifier 

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select row(s) from the table 'TTournamentToTeam'
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TTournamentToTeam_DeleteByUQ_TTournamentToTeam_TTournamentKeyTTeamKey]
@TTeamKey uniqueidentifier ,
@TTournamentKey uniqueidentifier ,
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON

-- DELETE a row from the table
DELETE	
FROM	[dbo].[TTournamentToTeam]
WHERE
	[TTeamKey] = @TTeamKey
 AND [TTournamentKey] = @TTournamentKey

-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR