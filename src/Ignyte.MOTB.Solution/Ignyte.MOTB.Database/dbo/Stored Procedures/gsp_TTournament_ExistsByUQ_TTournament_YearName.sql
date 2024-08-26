/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TTournament_ExistsByUQ_TTournament_YearName
						
AUTHOR	:	Ignyte Software Inc © 2011 (DLG 5.0.0.8)
DATE	:	8/12/2024 2:32:16 PM

INPUTS	: 
		@Name nvarchar(100) 
		@Year int 

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select row(s) from the table 'TTournament'
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TTournament_ExistsByUQ_TTournament_YearName]
@Name nvarchar(100) ,
@Year int ,
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON


SELECT CASE WHEN EXISTS (SELECT 1
FROM [dbo].[TTournament] WITH (NOLOCK)
WHERE [Name] = @Name
 AND [Year] = @Year)
THEN CAST (1 AS BIT)
ELSE CAST (0 AS BIT) END

-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR