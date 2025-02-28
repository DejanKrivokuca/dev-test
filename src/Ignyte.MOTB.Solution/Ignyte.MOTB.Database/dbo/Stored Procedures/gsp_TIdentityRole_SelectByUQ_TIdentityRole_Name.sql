/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TIdentityRole_SelectByUQ_TIdentityRole_Name
						
AUTHOR	:	Ignyte Software © 2011 (DLG 5.0.14.3)
DATE	:	2025-02-20 13:35:26

INPUTS	: 
		@Name varchar (50) 

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select row(s) from the table 'TIdentityRole'
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TIdentityRole_SelectByUQ_TIdentityRole_Name]
@Name varchar (50) ,
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON

-- SELECT a row from the table
SELECT	[Id],[Name],[TStamp],[DateCreated],[CreatedBy],[LastUpdatedBy],[Source]
FROM	[dbo].[TIdentityRole]
WHERE
	[Name] = @Name

-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR