/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TOfficialTournamentToGameType_SelectByUQ_TOfficialTournamentToGameType_TTournamentKeyTGameTypeKey
						
AUTHOR	:	Ignyte Software © 2011 (DLG 5.0.14.3)
DATE	:	2/10/2026 2:05:27 PM

INPUTS	: 
		@TGameTypeKey uniqueidentifier 
		@TTournamentKey uniqueidentifier 

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select row(s) from the table 'TOfficialTournamentToGameType'
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TOfficialTournamentToGameType_SelectByUQ_TOfficialTournamentToGameType_TTournamentKeyTGameTypeKey]
@TGameTypeKey uniqueidentifier ,
@TTournamentKey uniqueidentifier ,
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON

-- SELECT a row from the table
SELECT	[Key],[TTournamentKey],[TGameTypeKey],[TMessageBoard],[Prizepool],[FantasySalaryCup],[IsPlayableOfficially],[IsPlayableByGroup],[TStamp],[DateCreated],[CreatedBy],[LastUpdatedBy],[Source],[ShowTeamRecords],[MaxSpinCount]
FROM	[dbo].[TOfficialTournamentToGameType]
WHERE
	[TGameTypeKey] = @TGameTypeKey
 AND [TTournamentKey] = @TTournamentKey

-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR