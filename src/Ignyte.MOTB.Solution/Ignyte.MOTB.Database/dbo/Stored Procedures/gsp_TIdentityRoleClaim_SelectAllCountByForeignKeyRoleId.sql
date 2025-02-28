/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TIdentityRoleClaim_SelectAllCountByForeignKeyRoleId
						
AUTHOR	:	Ignyte Software © 2011 (DLG 5.0.14.3)
DATE	:	2025-02-20 13:35:27

INPUTS	: 
		@Id uniqueidentifier 
		

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select a row from the table 'TIdentityRoleClaim' 
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TIdentityRoleClaim_SelectAllCountByForeignKeyRoleId]
@Id uniqueidentifier ,
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON

-- Count rows of the table
SELECT COUNT(*)
FROM [dbo].[TIdentityRoleClaim]
WHERE [RoleId] = @Id


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR