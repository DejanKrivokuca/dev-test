/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TSetting_SelectAll
						
AUTHOR	:	Ignyte Software © 2011 (DLG 5.0.0.9)
DATE	:	2024-09-25 19:56:04

INPUTS	: 
		

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select all rows from the table 'TSetting' 
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TSetting_SelectAll]
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON

-- SELECT all row(s) from the table

SELECT *
FROM [dbo].[TSetting]

-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR