/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TIdentityLogin_ExistsByPrimaryKey
						
AUTHOR	:	Ignyte Software © 2011 (DLG 5.0.14.3)
DATE	:	2025-07-08 15:42:21

INPUTS	: 
		@Id uniqueidentifier 

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will check if the row exists in the table 'TIdentityLogin' or not
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TIdentityLogin_ExistsByPrimaryKey]
@Id uniqueidentifier ,
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON
-- SELECT row from the table
SELECT CASE WHEN EXISTS (SELECT 1
FROM [dbo].[TIdentityLogin] WITH (NOLOCK)
WHERE [Id] = @Id)
THEN CAST (1 AS BIT)
ELSE CAST (0 AS BIT) END


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR