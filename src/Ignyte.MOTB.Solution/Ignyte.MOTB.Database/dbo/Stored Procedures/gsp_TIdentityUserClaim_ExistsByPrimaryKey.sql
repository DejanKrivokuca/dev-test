/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TIdentityUserClaim_ExistsByPrimaryKey
						
AUTHOR	:	Ignyte Software Inc © 2011 (DLG 5.0.0.8)
DATE	:	8/12/2024 2:32:20 PM

INPUTS	: 
		@Id uniqueidentifier 

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will check if the row exists in the table 'TIdentityUserClaim' or not
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TIdentityUserClaim_ExistsByPrimaryKey]
@Id uniqueidentifier ,
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON
-- SELECT row from the table
SELECT CASE WHEN EXISTS (SELECT 1
FROM [dbo].[TIdentityUserClaim] WITH (NOLOCK)
WHERE [Id] = @Id)
THEN CAST (1 AS BIT)
ELSE CAST (0 AS BIT) END


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR