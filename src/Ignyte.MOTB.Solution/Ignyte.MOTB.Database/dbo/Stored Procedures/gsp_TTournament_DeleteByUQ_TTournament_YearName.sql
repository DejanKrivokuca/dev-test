/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TTournament_DeleteByUQ_TTournament_YearName
						
AUTHOR	:	Ignyte Software © 2011 (DLG 5.0.14.3)
DATE	:	13/08/2025 14:14:54

INPUTS	: 
		@Name nvarchar(100) 
		@Year int 

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select row(s) from the table 'TTournament'
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TTournament_DeleteByUQ_TTournament_YearName]
@Name nvarchar(100) ,
@Year int ,
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON

-- DELETE a row from the table
DELETE	
FROM	[dbo].[TTournament]
WHERE
	[Name] = @Name
 AND [Year] = @Year

-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR