/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TGroupToUser_SelectAllByForeignKeyTGroupKey
						
AUTHOR	:	Ignyte Software Inc © 2011 (DLG 5.0.0.8)
DATE	:	8/12/2024 2:32:16 PM

INPUTS	: 
		@Key uniqueidentifier 
		

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select a row from the table 'TGroupToUser' 
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TGroupToUser_SelectAllByForeignKeyTGroupKey]
@Key uniqueidentifier ,
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON

-- SELECT a row from the table
SELECT *
FROM [dbo].[TGroupToUser]
WHERE [TGroupKey] = @Key


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR