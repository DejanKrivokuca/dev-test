/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TRandomPickEntry_ExistsByPrimaryKey
						
AUTHOR	:	Ignyte Software © 2011 (DLG 5.0.14.3)
DATE	:	11/06/2025 15:36:42

INPUTS	: 
		@Key uniqueidentifier 

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will check if the row exists in the table 'TRandomPickEntry' or not
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TRandomPickEntry_ExistsByPrimaryKey]
@Key uniqueidentifier ,
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON
-- SELECT row from the table
SELECT CASE WHEN EXISTS (SELECT 1
FROM [dbo].[TRandomPickEntry] WITH (NOLOCK)
WHERE [Key] = @Key)
THEN CAST (1 AS BIT)
ELSE CAST (0 AS BIT) END


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR