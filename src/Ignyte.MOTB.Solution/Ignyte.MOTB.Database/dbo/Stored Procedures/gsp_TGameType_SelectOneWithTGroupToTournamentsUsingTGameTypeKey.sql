

/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TGameType_SelectOneWithTGroupToTournamentsUsingTGameTypeKey
						
AUTHOR	:	Ignyte Software © 2011 (DLG 5.0.12.0)
DATE	:	16/12/2024 17:24:45

INPUTS	: 
		@Key uniqueidentifier 

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select a row from the table 'TGameType' and also the respective child records from 'TGroupToTournaments'
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TGameType_SelectOneWithTGroupToTournamentsUsingTGameTypeKey]
@Key uniqueidentifier ,
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON

-- SELECT a row from the main table
											
EXEC gsp_TGameType_SelectByPrimaryKey @Key = @Key ,@dlgErrorCode=@dlgErrorCode
EXEC gsp_TGroupToTournament_SelectAllByForeignKeyTGameTypeKey  @Key = @Key, @dlgErrorCode=@dlgErrorCode

-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR