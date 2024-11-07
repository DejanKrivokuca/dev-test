/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TBracketSize_SelectAll
						
AUTHOR	:	Ignyte Software © 2011 (DLG 5.0.10.3)
DATE	:	2024-10-23 09:55:20

INPUTS	: 
		

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select all rows from the table 'TBracketSize' 
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TBracketSize_SelectAll]
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON

-- SELECT all row(s) from the table

SELECT *
FROM [dbo].[TBracketSize]

-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR