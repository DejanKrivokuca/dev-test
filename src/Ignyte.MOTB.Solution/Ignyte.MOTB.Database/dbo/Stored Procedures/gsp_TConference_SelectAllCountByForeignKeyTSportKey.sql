/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TConference_SelectAllCountByForeignKeyTSportKey
						
AUTHOR	:	Ignyte Software © 2011 (DLG 5.0.14.3)
DATE	:	2/27/2026 4:36:29 PM

INPUTS	: 
		@Key uniqueidentifier 
		

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select a row from the table 'TConference' 
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TConference_SelectAllCountByForeignKeyTSportKey]
@Key uniqueidentifier ,
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON

-- Count rows of the table
SELECT COUNT(*)
FROM [dbo].[TConference]
WHERE [TSportKey] = @Key


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR