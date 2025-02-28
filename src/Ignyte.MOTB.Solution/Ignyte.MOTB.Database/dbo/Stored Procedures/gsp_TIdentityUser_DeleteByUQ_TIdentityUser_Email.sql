/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TIdentityUser_DeleteByUQ_TIdentityUser_Email
						
AUTHOR	:	Ignyte Software © 2011 (DLG 5.0.14.3)
DATE	:	2025-02-20 13:35:26

INPUTS	: 
		@Email varchar (256) 

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select row(s) from the table 'TIdentityUser'
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TIdentityUser_DeleteByUQ_TIdentityUser_Email]
@Email varchar (256) ,
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON

-- DELETE a row from the table
DELETE	
FROM	[dbo].[TIdentityUser]
WHERE
	[Email] = @Email

-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR