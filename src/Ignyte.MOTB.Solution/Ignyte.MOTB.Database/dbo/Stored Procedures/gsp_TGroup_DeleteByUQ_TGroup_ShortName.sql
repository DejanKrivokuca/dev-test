/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TGroup_DeleteByUQ_TGroup_ShortName
						
AUTHOR	:	Ignyte Software Inc © 2011 (DLG 5.0.0.8)
DATE	:	8/12/2024 2:32:21 PM

INPUTS	: 
		@ShortName nvarchar(20) 

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select row(s) from the table 'TGroup'
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TGroup_DeleteByUQ_TGroup_ShortName]
@ShortName nvarchar(20) ,
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON

-- DELETE a row from the table
DELETE	
FROM	[dbo].[TGroup]
WHERE
	[ShortName] = @ShortName

-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR