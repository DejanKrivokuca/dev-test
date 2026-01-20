/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_VGroupToTournamentView_SelectAllCount
						
AUTHOR	:	Ignyte Software © 2011 (DLG 5.0.14.3)
DATE	:	2026-01-19 11:56:02

INPUTS	: 
		

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select all rows count from the table 'VGroupToTournamentView' 
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_VGroupToTournamentView_SelectAllCount]
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON

-- SELECT all row(s) count from the table
SELECT Count(*)
FROM [dbo].[VGroupToTournamentView]


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR