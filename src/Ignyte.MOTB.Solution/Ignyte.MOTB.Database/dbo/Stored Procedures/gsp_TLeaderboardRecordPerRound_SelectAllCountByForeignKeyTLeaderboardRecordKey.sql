/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TLeaderboardRecordPerRound_SelectAllCountByForeignKeyTLeaderboardRecordKey
						
AUTHOR	:	Ignyte Software © 2011 (DLG 5.0.14.3)
DATE	:	3/10/2025 9:41:37 AM

INPUTS	: 
		@Key uniqueidentifier 
		

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select a row from the table 'TLeaderboardRecordPerRound' 
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TLeaderboardRecordPerRound_SelectAllCountByForeignKeyTLeaderboardRecordKey]
@Key uniqueidentifier ,
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON

-- Count rows of the table
SELECT COUNT(*)
FROM [dbo].[TLeaderboardRecordPerRound]
WHERE [TLeaderboardRecordKey] = @Key


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR