/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TIdentityUserRole_SelectAllCount
						
AUTHOR	:	Ignyte Software Inc © 2011 (DLG 5.0.0.8)
DATE	:	8/12/2024 2:32:20 PM

INPUTS	: 
		

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select all rows count from the table 'TIdentityUserRole' 
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TIdentityUserRole_SelectAllCount]
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON

-- SELECT all row(s) count from the table
SELECT Count(*)
FROM [dbo].[TIdentityUserRole]


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR