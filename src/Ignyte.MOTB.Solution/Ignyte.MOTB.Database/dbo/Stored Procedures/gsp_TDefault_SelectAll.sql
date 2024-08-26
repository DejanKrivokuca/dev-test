/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TDefault_SelectAll
						
AUTHOR	:	Ignyte Software Inc © 2011 (DLG 5.0.0.8)
DATE	:	8/12/2024 2:32:18 PM

INPUTS	: 
		

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select all rows from the table 'TDefault' 
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TDefault_SelectAll]
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON

-- SELECT all row(s) from the table

SELECT *
FROM [dbo].[TDefault]

-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR