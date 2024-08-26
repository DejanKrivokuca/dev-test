/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TIdentityRoleClaim_SelectAllCount
						
AUTHOR	:	Ignyte Software Inc © 2011 (DLG 5.0.0.8)
DATE	:	8/12/2024 2:32:19 PM

INPUTS	: 
		

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select all rows count from the table 'TIdentityRoleClaim' 
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TIdentityRoleClaim_SelectAllCount]
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON

-- SELECT all row(s) count from the table
SELECT Count(*)
FROM [dbo].[TIdentityRoleClaim]


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR