/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TTournament_DeleteByUQ_TTournament_YearName
						
AUTHOR	:	Ignyte Software © 2011 (DLG 5.0.10.3)
DATE	:	2024-10-23 12:50:48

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