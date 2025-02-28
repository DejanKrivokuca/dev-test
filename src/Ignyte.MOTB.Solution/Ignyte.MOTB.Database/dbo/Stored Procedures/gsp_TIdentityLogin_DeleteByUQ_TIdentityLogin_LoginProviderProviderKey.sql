/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TIdentityLogin_DeleteByUQ_TIdentityLogin_LoginProviderProviderKey
						
AUTHOR	:	Ignyte Software © 2011 (DLG 5.0.14.3)
DATE	:	2025-02-20 13:35:26

INPUTS	: 
		@LoginProvider varchar (128) 
		@ProviderKey varchar (128) 

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select row(s) from the table 'TIdentityLogin'
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TIdentityLogin_DeleteByUQ_TIdentityLogin_LoginProviderProviderKey]
@LoginProvider varchar (128) ,
@ProviderKey varchar (128) ,
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON

-- DELETE a row from the table
DELETE	
FROM	[dbo].[TIdentityLogin]
WHERE
	[LoginProvider] = @LoginProvider
 AND [ProviderKey] = @ProviderKey

-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR