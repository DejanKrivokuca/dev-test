/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TTournament_SelectAllCount
						
AUTHOR	:	Ignyte Software © 2011 (DLG 5.0.10.3)
DATE	:	2024-10-23 12:50:48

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