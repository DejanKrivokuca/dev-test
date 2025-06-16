/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TRandomPickEntry_SelectAllCountByForeignKeyTOfficialTournamentToGameTypeKey
						
AUTHOR	:	Ignyte Software © 2011 (DLG 5.0.14.3)
DATE	:	11/06/2025 15:36:42

INPUTS	: 
		@Key uniqueidentifier 
		

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select a row from the table 'TRandomPickEntry' 
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TRandomPickEntry_SelectAllCountByForeignKeyTOfficialTournamentToGameTypeKey]
@Key uniqueidentifier ,
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON

-- Count rows of the table
SELECT COUNT(*)
FROM [dbo].[TRandomPickEntry]
WHERE [TOfficialTournamentToGameTypeKey] = @Key


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR