/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TGroup_ExistsByUQ_TGroup_ShortName
						
AUTHOR	:	Ignyte Software © 2011 (DLG 5.0.14.3)
DATE	:	2025-04-09 14:04:13

INPUTS	: 
		@ShortName nvarchar(20) 

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select row(s) from the table 'TGroup'
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TGroup_ExistsByUQ_TGroup_ShortName]
@ShortName nvarchar(20) ,
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON


SELECT CASE WHEN EXISTS (SELECT 1
FROM [dbo].[TGroup] WITH (NOLOCK)
WHERE [ShortName] = @ShortName)
THEN CAST (1 AS BIT)
ELSE CAST (0 AS BIT) END

-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR