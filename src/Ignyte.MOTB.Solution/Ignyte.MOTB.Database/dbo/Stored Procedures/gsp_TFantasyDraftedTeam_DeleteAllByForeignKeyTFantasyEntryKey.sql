/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TFantasyDraftedTeam_DeleteAllByForeignKeyTFantasyEntryKey
						
AUTHOR	:	Ignyte Software Inc © 2011 (DLG 5.0.0.8)
DATE	:	8/12/2024 2:32:21 PM

INPUTS	: 
		@Key uniqueidentifier 
		

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select a row from the table 'TFantasyDraftedTeam' 
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TFantasyDraftedTeam_DeleteAllByForeignKeyTFantasyEntryKey]
@Key uniqueidentifier ,
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON

DELETE	
FROM [dbo].[TFantasyDraftedTeam]
WHERE [TFantasyEntryKey] = @Key


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR