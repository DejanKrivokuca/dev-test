/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TTournament_SelectByUQ_TTournament_YearName
						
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
CREATE PROCEDURE [dbo].[gsp_TTournament_SelectByUQ_TTournament_YearName]
@Name nvarchar(100) ,
@Year int ,
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON

-- SELECT a row from the table
SELECT	[Key],[TSportKey],[MasterTBracketKey],[Name],[Year],[DateTimeStart],[TStamp],[DateCreated],[CreatedBy],[LastUpdatedBy],[Source]
FROM	[dbo].[TTournament]
WHERE
	[Name] = @Name
 AND [Year] = @Year

-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR