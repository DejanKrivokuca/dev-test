/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TGroup_ExistsByUQ_TGroup_IsSystem_One
						
AUTHOR	:	Ignyte Software © 2011 (DLG 5.0.14.3)
DATE	:	2025-09-19 12:12:53

INPUTS	: 
		@IsSystem bit 

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select row(s) from the table 'TGroup'
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TGroup_ExistsByUQ_TGroup_IsSystem_One]
@IsSystem bit ,
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON


SELECT CASE WHEN EXISTS (SELECT 1
FROM [dbo].[TGroup] WITH (NOLOCK)
WHERE [IsSystem] = @IsSystem)
THEN CAST (1 AS BIT)
ELSE CAST (0 AS BIT) END

-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR