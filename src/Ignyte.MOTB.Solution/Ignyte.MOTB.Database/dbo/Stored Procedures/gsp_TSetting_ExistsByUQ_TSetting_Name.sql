/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TSetting_ExistsByUQ_TSetting_Name
						
AUTHOR	:	Ignyte Software © 2011 (DLG 5.0.0.9)
DATE	:	2024-09-25 19:56:04

INPUTS	: 
		@Name nvarchar(50) 

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select row(s) from the table 'TSetting'
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TSetting_ExistsByUQ_TSetting_Name]
@Name nvarchar(50) ,
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON


SELECT CASE WHEN EXISTS (SELECT 1
FROM [dbo].[TSetting] WITH (NOLOCK)
WHERE [Name] = @Name)
THEN CAST (1 AS BIT)
ELSE CAST (0 AS BIT) END

-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR