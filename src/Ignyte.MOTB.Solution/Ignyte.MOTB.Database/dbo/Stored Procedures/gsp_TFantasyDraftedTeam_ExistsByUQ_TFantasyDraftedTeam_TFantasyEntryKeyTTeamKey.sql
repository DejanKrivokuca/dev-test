/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TFantasyDraftedTeam_ExistsByUQ_TFantasyDraftedTeam_TFantasyEntryKeyTTeamKey
						
AUTHOR	:	Ignyte Software Inc © 2011 (DLG 5.0.0.8)
DATE	:	8/12/2024 2:32:21 PM

INPUTS	: 
		@TFantasyEntryKey uniqueidentifier 
		@TTeamKey uniqueidentifier 

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select row(s) from the table 'TFantasyDraftedTeam'
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TFantasyDraftedTeam_ExistsByUQ_TFantasyDraftedTeam_TFantasyEntryKeyTTeamKey]
@TFantasyEntryKey uniqueidentifier ,
@TTeamKey uniqueidentifier ,
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON


SELECT CASE WHEN EXISTS (SELECT 1
FROM [dbo].[TFantasyDraftedTeam] WITH (NOLOCK)
WHERE [TFantasyEntryKey] = @TFantasyEntryKey
 AND [TTeamKey] = @TTeamKey)
THEN CAST (1 AS BIT)
ELSE CAST (0 AS BIT) END

-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR