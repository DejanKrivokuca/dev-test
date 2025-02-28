/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TIdentityUserRole_ExistsByUQ_TIdentityUserRole_UserIdRoleId
						
AUTHOR	:	Ignyte Software © 2011 (DLG 5.0.14.3)
DATE	:	2025-02-20 13:35:27

INPUTS	: 
		@RoleId uniqueidentifier 
		@UserId uniqueidentifier 

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select row(s) from the table 'TIdentityUserRole'
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TIdentityUserRole_ExistsByUQ_TIdentityUserRole_UserIdRoleId]
@RoleId uniqueidentifier ,
@UserId uniqueidentifier ,
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON


SELECT CASE WHEN EXISTS (SELECT 1
FROM [dbo].[TIdentityUserRole] WITH (NOLOCK)
WHERE [RoleId] = @RoleId
 AND [UserId] = @UserId)
THEN CAST (1 AS BIT)
ELSE CAST (0 AS BIT) END

-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR