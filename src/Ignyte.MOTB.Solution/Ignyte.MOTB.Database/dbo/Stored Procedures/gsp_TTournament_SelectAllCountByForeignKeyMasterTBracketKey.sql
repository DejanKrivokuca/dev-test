/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TTournament_SelectAllCountByForeignKeyMasterTBracketKey
						
AUTHOR	:	Ignyte Software Inc © 2011 (DLG 5.0.0.8)
DATE	:	8/12/2024 2:32:16 PM

INPUTS	: 
		@Key uniqueidentifier 
		

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select a row from the table 'TTournament' 
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TTournament_SelectAllCountByForeignKeyMasterTBracketKey]
@Key uniqueidentifier ,
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON

-- Count rows of the table
SELECT COUNT(*)
FROM [dbo].[TTournament]
WHERE [MasterTBracketKey] = @Key


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR