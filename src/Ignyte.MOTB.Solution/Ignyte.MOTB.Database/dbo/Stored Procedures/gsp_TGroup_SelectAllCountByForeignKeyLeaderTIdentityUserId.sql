/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TGroup_SelectAllCountByForeignKeyLeaderTIdentityUserId
						
AUTHOR	:	Ignyte Software © 2011 (DLG 5.0.14.3)
DATE	:	2025-12-26 19:10:49

INPUTS	: 
		@Id uniqueidentifier 
		

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select a row from the table 'TGroup' 
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TGroup_SelectAllCountByForeignKeyLeaderTIdentityUserId]
@Id uniqueidentifier ,
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON

-- Count rows of the table
SELECT COUNT(*)
FROM [dbo].[TGroup]
WHERE [LeaderTIdentityUserId] = @Id


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR