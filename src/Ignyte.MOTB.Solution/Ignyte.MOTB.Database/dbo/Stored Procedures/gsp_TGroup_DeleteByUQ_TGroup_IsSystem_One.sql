/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TGroup_DeleteByUQ_TGroup_IsSystem_One
						
AUTHOR	:	Ignyte Software © 2011 (DLG 5.0.14.3)
DATE	:	2025-09-19 12:12:53

INPUTS	: 
		@IsSystem bit 

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select row(s) from the table 'TGroup'
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TGroup_DeleteByUQ_TGroup_IsSystem_One]
@IsSystem bit ,
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON

-- DELETE a row from the table
DELETE	
FROM	[dbo].[TGroup]
WHERE
	[IsSystem] = @IsSystem

-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR