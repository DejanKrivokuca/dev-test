/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TTraditionalEntry_DeleteAllByForeignKeyTOfficialTournamentToGameTypeKey
						
AUTHOR	:	Ignyte Software Inc © 2011 (DLG 5.0.0.8)
DATE	:	8/12/2024 2:32:19 PM

INPUTS	: 
		@Key uniqueidentifier 
		

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select a row from the table 'TTraditionalEntry' 
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TTraditionalEntry_DeleteAllByForeignKeyTOfficialTournamentToGameTypeKey]
@Key uniqueidentifier ,
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON

DELETE	
FROM [dbo].[TTraditionalEntry]
WHERE [TOfficialTournamentToGameTypeKey] = @Key


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR