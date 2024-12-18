

/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TGameType_DeleteByUQ_TGameType_Name
						
AUTHOR	:	Ignyte Software © 2011 (DLG 5.0.12.0)
DATE	:	16/12/2024 17:24:45

INPUTS	: 
		@Name nvarchar(50) 

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select row(s) from the table 'TGameType'
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TGameType_DeleteByUQ_TGameType_Name]
@Name nvarchar(50) ,
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON

-- DELETE a row from the table
DELETE	
FROM	[dbo].[TGameType]
WHERE
	[Name] = @Name

-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR