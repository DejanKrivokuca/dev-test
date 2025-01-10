/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_VEntry_SelectByPrimaryKey
						
AUTHOR	:	Ignyte Software © 2011 (DLG 5.0.12.0)
DATE	:	2025-01-09 18:35:25

INPUTS	: 
		@Key uniqueidentifier 

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select a row from the table 'VEntry' 
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_VEntry_SelectByPrimaryKey]
@Key uniqueidentifier ,
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON

-- SELECT a row from the table
SELECT *
FROM [dbo].[VEntry]
WHERE [Key] = @Key


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR