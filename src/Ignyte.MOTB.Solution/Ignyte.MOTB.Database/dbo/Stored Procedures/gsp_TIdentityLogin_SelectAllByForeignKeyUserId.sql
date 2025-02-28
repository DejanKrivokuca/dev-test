/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TIdentityLogin_SelectAllByForeignKeyUserId
						
AUTHOR	:	Ignyte Software © 2011 (DLG 5.0.14.3)
DATE	:	2025-02-20 13:35:26

INPUTS	: 
		@Id uniqueidentifier 
		

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select a row from the table 'TIdentityLogin' 
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TIdentityLogin_SelectAllByForeignKeyUserId]
@Id uniqueidentifier ,
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON

-- SELECT a row from the table
SELECT *
FROM [dbo].[TIdentityLogin]
WHERE [UserId] = @Id


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR