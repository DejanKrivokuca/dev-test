/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TIdentityLogin_Delete
						
AUTHOR	:	Ignyte Software Inc © 2011 (DLG 5.0.0.8)
DATE	:	8/12/2024 2:32:19 PM

INPUTS	: 
		@Id uniqueidentifier  

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will delete 1 row from the table 'TIdentityLogin' 

----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TIdentityLogin_Delete]
@Id uniqueidentifier , 
@dlgErrorCode int OUTPUT

AS

SET NOCOUNT ON

-- DELETE a row from the table
DELETE FROM [dbo].[TIdentityLogin]
WHERE
[Id] = @Id


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR