/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TOfficialTournamentToGameType_SelectAllCount
						
AUTHOR	:	Ignyte Software © 2011 (DLG 5.0.12.0)
DATE	:	04/12/2024 13:41:18

INPUTS	: 
		

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select all rows count from the table 'TOfficialTournamentToGameType' 
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TOfficialTournamentToGameType_SelectAllCount]
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON

-- SELECT all row(s) count from the table
SELECT Count(*)
FROM [dbo].[TOfficialTournamentToGameType]


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR