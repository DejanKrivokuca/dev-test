/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TIdentityUser_DeleteByUQ_TIdentityUser_Email
						
AUTHOR	:	Ignyte Software Inc © 2011 (DLG 5.0.0.8)
DATE	:	8/12/2024 2:32:17 PM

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