/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TPaymentRecord_SelectAllCountByForeignKeyTGroupToTournamentKey
						
AUTHOR	:	Ignyte Software © 2011 (DLG 5.0.14.3)
DATE	:	2025-12-16 21:18:57

INPUTS	: 
		@Key uniqueidentifier 
		

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select a row from the table 'TPaymentRecord' 
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TPaymentRecord_SelectAllCountByForeignKeyTGroupToTournamentKey]
@Key uniqueidentifier ,
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON

-- Count rows of the table
SELECT COUNT(*)
FROM [dbo].[TPaymentRecord]
WHERE [TGroupToTournamentKey] = @Key


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR