/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TMessageBoardItem_SelectAllCountByForeignKeyTMessageBoardKey
						
AUTHOR	:	Ignyte Software Inc © 2011 (DLG 5.0.0.8)
DATE	:	8/12/2024 2:32:15 PM

INPUTS	: 
		@Key uniqueidentifier 
		

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select a row from the table 'TMessageBoardItem' 
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TMessageBoardItem_SelectAllCountByForeignKeyTMessageBoardKey]
@Key uniqueidentifier ,
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON

-- Count rows of the table
SELECT COUNT(*)
FROM [dbo].[TMessageBoardItem]
WHERE [TMessageBoardKey] = @Key


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR