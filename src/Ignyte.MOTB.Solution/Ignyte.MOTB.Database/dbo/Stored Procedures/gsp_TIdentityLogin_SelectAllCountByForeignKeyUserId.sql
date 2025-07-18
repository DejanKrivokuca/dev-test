/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TIdentityLogin_SelectAllCountByForeignKeyUserId
						
AUTHOR	:	Ignyte Software © 2011 (DLG 5.0.14.3)
DATE	:	2025-07-08 15:42:21

INPUTS	: 
		@Id uniqueidentifier 
		

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select a row from the table 'TIdentityLogin' 
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TIdentityLogin_SelectAllCountByForeignKeyUserId]
@Id uniqueidentifier ,
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON

-- Count rows of the table
SELECT COUNT(*)
FROM [dbo].[TIdentityLogin]
WHERE [UserId] = @Id


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR