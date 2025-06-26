/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TBanner_SelectAllCount
						
AUTHOR	:	Ignyte Software © 2011 (DLG 5.0.14.3)
DATE	:	25/06/2025 16:01:37

INPUTS	: 
		

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select all rows count from the table 'TBanner' 
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TBanner_SelectAllCount]
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON

-- SELECT all row(s) count from the table
SELECT Count(*)
FROM [dbo].[TBanner]


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR