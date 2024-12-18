

/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TGameType_SelectAllCount
						
AUTHOR	:	Ignyte Software © 2011 (DLG 5.0.12.0)
DATE	:	16/12/2024 17:24:45

INPUTS	: 
		

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select all rows count from the table 'TGameType' 
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TGameType_SelectAllCount]
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON

-- SELECT all row(s) count from the table
SELECT Count(*)
FROM [dbo].[TGameType]


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR