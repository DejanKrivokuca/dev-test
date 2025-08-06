/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TOfficialTournamentToGameType_SelectAllByForeignKeyTTournamentKey
						
AUTHOR	:	Ignyte Software © 2011 (DLG 5.0.14.3)
DATE	:	05/08/2025 17:01:13

INPUTS	: 
		@Key uniqueidentifier 
		

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select a row from the table 'TOfficialTournamentToGameType' 
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TOfficialTournamentToGameType_SelectAllByForeignKeyTTournamentKey]
@Key uniqueidentifier ,
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON

-- SELECT a row from the table
SELECT *
FROM [dbo].[TOfficialTournamentToGameType]
WHERE [TTournamentKey] = @Key


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR