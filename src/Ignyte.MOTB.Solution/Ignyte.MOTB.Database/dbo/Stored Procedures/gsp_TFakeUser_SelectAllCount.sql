/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TFakeUser_SelectAllCount
						
AUTHOR	:	Ignyte Software © 2011 (DLG 5.0.14.3)
DATE	:	2025-02-06 15:34:08

INPUTS	: 
		

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select all rows count from the table 'TFakeUser' 
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TFakeUser_SelectAllCount]
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON

-- SELECT all row(s) count from the table
SELECT Count(*)
FROM [dbo].[TFakeUser]


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR