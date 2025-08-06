/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TOfficialTournamentToGameType_DeleteByUQ_TOfficialTournamentToGameType_TTournamentKeyTGameTypeKey
						
AUTHOR	:	Ignyte Software © 2011 (DLG 5.0.14.3)
DATE	:	05/08/2025 17:01:13

INPUTS	: 
		@TGameTypeKey uniqueidentifier 
		@TTournamentKey uniqueidentifier 

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select row(s) from the table 'TOfficialTournamentToGameType'
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TOfficialTournamentToGameType_DeleteByUQ_TOfficialTournamentToGameType_TTournamentKeyTGameTypeKey]
@TGameTypeKey uniqueidentifier ,
@TTournamentKey uniqueidentifier ,
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON

-- DELETE a row from the table
DELETE	
FROM	[dbo].[TOfficialTournamentToGameType]
WHERE
	[TGameTypeKey] = @TGameTypeKey
 AND [TTournamentKey] = @TTournamentKey

-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR