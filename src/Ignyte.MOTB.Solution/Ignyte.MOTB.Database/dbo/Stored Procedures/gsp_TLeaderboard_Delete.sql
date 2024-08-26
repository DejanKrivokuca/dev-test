/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TLeaderboard_Delete
						
AUTHOR	:	Ignyte Software Inc © 2011 (DLG 4.0.8.0)
DATE	:	2/12/2024 10:19:04 AM

INPUTS	: 
		@Key uniqueidentifier  

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will delete 1 row from the table 'TLeaderboard' 

----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TLeaderboard_Delete]
@Key uniqueidentifier , 
@dlgErrorCode int OUTPUT

AS

SET NOCOUNT ON

-- DELETE a row from the table
DELETE FROM [dbo].[TLeaderboard]
WHERE
[Key] = @Key


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR