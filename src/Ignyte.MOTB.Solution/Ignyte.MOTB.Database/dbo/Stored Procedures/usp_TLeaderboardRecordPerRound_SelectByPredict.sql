/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TLeaderboardRecordPerRound_SelectByField
						
AUTHOR	:	Tijana Zivkovic
DATE	:	2025-03-07 17:00:00

INPUTS	: 
		@Predict varchar(1000)

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select row(s) from the table 'TLeaderboardRecordPerRound' filtered by predict
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[usp_TLeaderboardRecordPerRound_SelectByPredict]
@Predict varchar(1000),
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON
-- SELECT row(s) from the table
DECLARE @Query nvarchar(2000)

SET @Query = N'SELECT * FROM [dbo].[TLeaderboardRecordPerRound] WHERE ' + @Predict

EXEC sp_executesql @Query

-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR