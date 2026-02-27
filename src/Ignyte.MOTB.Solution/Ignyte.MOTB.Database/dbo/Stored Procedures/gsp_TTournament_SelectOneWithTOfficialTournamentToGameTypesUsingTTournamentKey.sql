/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TTournament_SelectOneWithTOfficialTournamentToGameTypesUsingTTournamentKey
						
AUTHOR	:	Ignyte Software © 2011 (DLG 5.0.14.3)
DATE	:	2/26/2026 5:19:40 PM

INPUTS	: 
		@Key uniqueidentifier 

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select a row from the table 'TTournament' and also the respective child records from 'TOfficialTournamentToGameTypes'
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TTournament_SelectOneWithTOfficialTournamentToGameTypesUsingTTournamentKey]
@Key uniqueidentifier ,
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON

-- SELECT a row from the main table
											
EXEC gsp_TTournament_SelectByPrimaryKey @Key = @Key ,@dlgErrorCode=@dlgErrorCode
EXEC gsp_TOfficialTournamentToGameType_SelectAllByForeignKeyTTournamentKey  @Key = @Key, @dlgErrorCode=@dlgErrorCode

-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR