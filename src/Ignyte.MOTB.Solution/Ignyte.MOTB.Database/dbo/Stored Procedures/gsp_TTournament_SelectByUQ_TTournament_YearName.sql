/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TTournament_SelectByUQ_TTournament_YearName
						
AUTHOR	:	Ignyte Software © 2011 (DLG 5.0.12.0)
DATE	:	11/15/2024 3:52:47 PM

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
SELECT	[Key],[TSportKey],[MasterTBracketKey],[TBracketSizeKey],[Name],[Year],[DateTimeStart],[MaxEntriesPerPlayer],[TStamp],[DateCreated],[CreatedBy],[LastUpdatedBy],[Source],[DateTimeEnd]
FROM	[dbo].[TTournament]
WHERE
	[Name] = @Name
 AND [Year] = @Year

-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR