/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TSport_SelectByUQ_TSport_Name
						
AUTHOR	:	Ignyte Software Inc © 2011 (DLG 5.0.0.8)
DATE	:	8/12/2024 2:32:19 PM

INPUTS	: 
		@Name nvarchar(50) 

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select row(s) from the table 'TSport'
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TSport_SelectByUQ_TSport_Name]
@Name nvarchar(50) ,
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON

-- SELECT a row from the table
SELECT	[Key],[Name],[IsActive],[TStamp],[DateCreated],[CreatedBy],[LastUpdatedBy],[Source]
FROM	[dbo].[TSport]
WHERE
	[Name] = @Name

-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR