/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TIdentityUserRole_SelectByUQ_TIdentityUserRole_UserIdRoleId
						
AUTHOR	:	Ignyte Software © 2011 (DLG 5.0.14.3)
DATE	:	2025-07-08 15:42:21

INPUTS	: 
		@RoleId uniqueidentifier 
		@UserId uniqueidentifier 

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select row(s) from the table 'TIdentityUserRole'
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TIdentityUserRole_SelectByUQ_TIdentityUserRole_UserIdRoleId]
@RoleId uniqueidentifier ,
@UserId uniqueidentifier ,
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON

-- SELECT a row from the table
SELECT	[Id],[UserId],[RoleId],[Source],[TStamp],[DateCreated],[CreatedBy],[LastUpdatedBy]
FROM	[dbo].[TIdentityUserRole]
WHERE
	[RoleId] = @RoleId
 AND [UserId] = @UserId

-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR