

/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TOfficialTournamentToGameType_Delete
						
AUTHOR	:	Ignyte Software © 2011 (DLG 5.0.12.0)
DATE	:	12/3/2024 10:37:21 AM

INPUTS	: 
		@Key uniqueidentifier  

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will delete 1 row from the table 'TOfficialTournamentToGameType' 

----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TOfficialTournamentToGameType_Delete]
@Key uniqueidentifier , 
@dlgErrorCode int OUTPUT

AS

SET NOCOUNT ON

-- DELETE a row from the table
DELETE FROM [dbo].[TOfficialTournamentToGameType]
WHERE
[Key] = @Key


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR