/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TGame_Delete
						
AUTHOR	:	DLG Software © 2011 (DLG 5.0.14.3)
DATE	:	30/01/2025 14:57:41

INPUTS	: 
		@Key uniqueidentifier  

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will delete 1 row from the table 'TGame' 

----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TGame_Delete]
@Key uniqueidentifier , 
@dlgErrorCode int OUTPUT

AS

SET NOCOUNT ON

-- DELETE a row from the table
DELETE FROM [dbo].[TGame]
WHERE
[Key] = @Key


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR