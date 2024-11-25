/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TTournament_DeleteAllByForeignKeyTSportKey
						
AUTHOR	:	Ignyte Software © 2011 (DLG 5.0.12.0)
DATE	:	11/15/2024 3:52:47 PM

INPUTS	: 
		@Key uniqueidentifier 
		

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select a row from the table 'TTournament' 
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TTournament_DeleteAllByForeignKeyTSportKey]
@Key uniqueidentifier ,
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON

DELETE	
FROM [dbo].[TTournament]
WHERE [TSportKey] = @Key


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR