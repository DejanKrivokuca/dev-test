/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TRandomPickEntry_SelectAllCount
						
AUTHOR	:	Ignyte Software © 2011 (DLG 5.0.14.3)
DATE	:	11/06/2025 15:36:42

INPUTS	: 
		

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select all rows count from the table 'TRandomPickEntry' 
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TRandomPickEntry_SelectAllCount]
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON

-- SELECT all row(s) count from the table
SELECT Count(*)
FROM [dbo].[TRandomPickEntry]


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR