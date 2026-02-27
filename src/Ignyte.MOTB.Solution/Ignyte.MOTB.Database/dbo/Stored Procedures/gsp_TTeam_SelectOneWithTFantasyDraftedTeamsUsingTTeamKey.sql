/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TTeam_SelectOneWithTFantasyDraftedTeamsUsingTTeamKey
						
AUTHOR	:	Ignyte Software © 2011 (DLG 5.0.14.3)
DATE	:	2/27/2026 4:36:30 PM

INPUTS	: 
		@Key uniqueidentifier 

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select a row from the table 'TTeam' and also the respective child records from 'TFantasyDraftedTeams'
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TTeam_SelectOneWithTFantasyDraftedTeamsUsingTTeamKey]
@Key uniqueidentifier ,
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON

-- SELECT a row from the main table
											
EXEC gsp_TTeam_SelectByPrimaryKey @Key = @Key ,@dlgErrorCode=@dlgErrorCode
EXEC gsp_TFantasyDraftedTeam_SelectAllByForeignKeyTTeamKey  @Key = @Key, @dlgErrorCode=@dlgErrorCode

-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR