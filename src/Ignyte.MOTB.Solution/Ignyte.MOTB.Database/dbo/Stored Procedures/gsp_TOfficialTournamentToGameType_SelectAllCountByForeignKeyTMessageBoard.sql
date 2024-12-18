/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TOfficialTournamentToGameType_SelectAllCountByForeignKeyTMessageBoard
						
AUTHOR	:	Ignyte Software © 2011 (DLG 5.0.12.0)
DATE	:	04/12/2024 13:41:18

INPUTS	: 
		@Key uniqueidentifier 
		

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select a row from the table 'TOfficialTournamentToGameType' 
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TOfficialTournamentToGameType_SelectAllCountByForeignKeyTMessageBoard]
@Key uniqueidentifier ,
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON

-- Count rows of the table
SELECT COUNT(*)
FROM [dbo].[TOfficialTournamentToGameType]
WHERE [TMessageBoard] = @Key


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR