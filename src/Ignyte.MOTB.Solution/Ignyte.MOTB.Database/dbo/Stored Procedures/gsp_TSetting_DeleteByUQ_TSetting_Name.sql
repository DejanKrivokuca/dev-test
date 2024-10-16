/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TSetting_DeleteByUQ_TSetting_Name
						
AUTHOR	:	Ignyte Software © 2011 (DLG 5.0.0.9)
DATE	:	2024-09-25 19:56:04

INPUTS	: 
		@Name nvarchar(50) 

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select row(s) from the table 'TSetting'
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TSetting_DeleteByUQ_TSetting_Name]
@Name nvarchar(50) ,
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON

-- DELETE a row from the table
DELETE	
FROM	[dbo].[TSetting]
WHERE
	[Name] = @Name

-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR