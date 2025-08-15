/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TTournament_SelectAllCount
						
AUTHOR	:	Ignyte Software © 2011 (DLG 5.0.14.3)
DATE	:	13/08/2025 14:14:54

INPUTS	: 
		

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select all rows count from the table 'TTournament' 
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TTournament_SelectAllCount]
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON

-- SELECT all row(s) count from the table
SELECT Count(*)
FROM [dbo].[TTournament]


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR