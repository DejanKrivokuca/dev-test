/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TIdentityUserClaim_SelectAllCount
						
AUTHOR	:	Ignyte Software © 2011 (DLG 5.0.14.3)
DATE	:	2025-07-08 15:42:21

INPUTS	: 
		

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select all rows count from the table 'TIdentityUserClaim' 
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TIdentityUserClaim_SelectAllCount]
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON

-- SELECT all row(s) count from the table
SELECT Count(*)
FROM [dbo].[TIdentityUserClaim]


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR