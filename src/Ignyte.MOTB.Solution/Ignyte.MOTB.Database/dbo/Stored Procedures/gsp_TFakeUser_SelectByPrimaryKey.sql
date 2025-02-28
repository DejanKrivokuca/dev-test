/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TFakeUser_SelectByPrimaryKey
						
AUTHOR	:	Ignyte Software © 2011 (DLG 5.0.14.3)
DATE	:	2025-02-06 15:34:08

INPUTS	: 
		@Key uniqueidentifier 

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select a row from the table 'TFakeUser' 
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TFakeUser_SelectByPrimaryKey]
@Key uniqueidentifier ,
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON

-- SELECT a row from the table
SELECT *
FROM [dbo].[TFakeUser]
WHERE [Key] = @Key


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR