/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TGroup_ExistsByUQ_TGroup_Name
						
AUTHOR	:	Ignyte Software Inc © 2011 (DLG 5.0.0.8)
DATE	:	8/12/2024 2:32:21 PM

INPUTS	: 
		@Name nvarchar(50) 

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select row(s) from the table 'TGroup'
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TGroup_ExistsByUQ_TGroup_Name]
@Name nvarchar(50) ,
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON


SELECT CASE WHEN EXISTS (SELECT 1
FROM [dbo].[TGroup] WITH (NOLOCK)
WHERE [Name] = @Name)
THEN CAST (1 AS BIT)
ELSE CAST (0 AS BIT) END

-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR