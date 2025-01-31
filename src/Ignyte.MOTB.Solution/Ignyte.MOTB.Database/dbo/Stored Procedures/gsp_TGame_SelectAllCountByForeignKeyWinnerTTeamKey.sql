/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TGame_SelectAllCountByForeignKeyWinnerTTeamKey
						
AUTHOR	:	DLG Software © 2011 (DLG 5.0.14.3)
DATE	:	30/01/2025 14:57:41

INPUTS	: 
		@Key uniqueidentifier 
		

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select a row from the table 'TGame' 
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TGame_SelectAllCountByForeignKeyWinnerTTeamKey]
@Key uniqueidentifier ,
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON

-- Count rows of the table
SELECT COUNT(*)
FROM [dbo].[TGame]
WHERE [WinnerTTeamKey] = @Key


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR