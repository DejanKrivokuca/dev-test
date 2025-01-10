/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_VEntry_SelectAllCount
						
AUTHOR	:	Ignyte Software © 2011 (DLG 5.0.12.0)
DATE	:	2025-01-09 18:35:25

INPUTS	: 
		

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select all rows count from the table 'VEntry' 
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_VEntry_SelectAllCount]
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON

-- SELECT all row(s) count from the table
SELECT Count(*)
FROM [dbo].[VEntry]


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR