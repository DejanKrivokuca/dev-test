/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TIdentityUser_ExistsByUQ_TIdentityUser_Username
						
AUTHOR	:	Ignyte Software Inc © 2011 (DLG 5.0.0.8)
DATE	:	8/12/2024 2:32:17 PM

INPUTS	: 
		@Username varchar (256) 

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select row(s) from the table 'TIdentityUser'
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TIdentityUser_ExistsByUQ_TIdentityUser_Username]
@Username varchar (256) ,
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON


SELECT CASE WHEN EXISTS (SELECT 1
FROM [dbo].[TIdentityUser] WITH (NOLOCK)
WHERE [Username] = @Username)
THEN CAST (1 AS BIT)
ELSE CAST (0 AS BIT) END

-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR