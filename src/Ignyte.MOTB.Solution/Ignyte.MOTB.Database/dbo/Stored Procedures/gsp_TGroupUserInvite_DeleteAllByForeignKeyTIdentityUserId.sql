/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TGroupUserInvite_DeleteAllByForeignKeyTIdentityUserId
						
AUTHOR	:	Ignyte Software © 2011 (DLG 5.0.14.3)
DATE	:	2025-01-22 12:39:15

INPUTS	: 
		@Id uniqueidentifier 
		

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select a row from the table 'TGroupUserInvite' 
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TGroupUserInvite_DeleteAllByForeignKeyTIdentityUserId]
@Id uniqueidentifier ,
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON

DELETE	
FROM [dbo].[TGroupUserInvite]
WHERE [TIdentityUserId] = @Id


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR