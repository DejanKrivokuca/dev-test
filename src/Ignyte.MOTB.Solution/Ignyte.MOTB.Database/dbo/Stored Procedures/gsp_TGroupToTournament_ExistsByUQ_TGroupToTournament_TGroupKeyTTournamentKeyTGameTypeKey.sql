/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TGroupToTournament_ExistsByUQ_TGroupToTournament_TGroupKeyTTournamentKeyTGameTypeKey
						
AUTHOR	:	Ignyte Software Inc © 2011 (DLG 5.0.0.8)
DATE	:	8/12/2024 2:32:23 PM

INPUTS	: 
		@TGameTypeKey uniqueidentifier 
		@TGroupKey uniqueidentifier 
		@TTournamentKey uniqueidentifier 

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select row(s) from the table 'TGroupToTournament'
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TGroupToTournament_ExistsByUQ_TGroupToTournament_TGroupKeyTTournamentKeyTGameTypeKey]
@TGameTypeKey uniqueidentifier ,
@TGroupKey uniqueidentifier ,
@TTournamentKey uniqueidentifier ,
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON


SELECT CASE WHEN EXISTS (SELECT 1
FROM [dbo].[TGroupToTournament] WITH (NOLOCK)
WHERE [TGameTypeKey] = @TGameTypeKey
 AND [TGroupKey] = @TGroupKey
 AND [TTournamentKey] = @TTournamentKey)
THEN CAST (1 AS BIT)
ELSE CAST (0 AS BIT) END

-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR