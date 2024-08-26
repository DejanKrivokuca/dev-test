/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TMessageBoard_SelectOneWithTOfficialTournamentToGameTypesUsingTMessageBoard
						
AUTHOR	:	Ignyte Software Inc © 2011 (DLG 5.0.0.8)
DATE	:	8/12/2024 2:32:20 PM

INPUTS	: 
		@Key uniqueidentifier 

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select a row from the table 'TMessageBoard' and also the respective child records from 'TOfficialTournamentToGameTypes'
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TMessageBoard_SelectOneWithTOfficialTournamentToGameTypesUsingTMessageBoard]
@Key uniqueidentifier ,
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON

-- SELECT a row from the main table
											
EXEC gsp_TMessageBoard_SelectByPrimaryKey @Key = @Key ,@dlgErrorCode=@dlgErrorCode
EXEC gsp_TOfficialTournamentToGameType_SelectAllByForeignKeyTMessageBoard  @Key = @Key, @dlgErrorCode=@dlgErrorCode

-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR