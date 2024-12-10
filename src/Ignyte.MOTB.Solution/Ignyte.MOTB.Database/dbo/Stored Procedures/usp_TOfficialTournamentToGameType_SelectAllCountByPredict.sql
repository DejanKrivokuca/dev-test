
/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : usp_TOfficialTournamentToGameType_SelectAllCountByPredict
						
AUTHOR	:	Dejan Krivokuca
DATE	:	2024-10-21 14:15:00

INPUTS	: 
		@Predict varchar(1000)

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select all rows count from the table 'TOfficialTournamentToGameType' 
				filtered by predict value 
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[usp_TOfficialTournamentToGameType_SelectAllCountByPredict]
@Predict varchar(1000),
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON
-- SELECT all row(s) count from the table filtered by field value
DECLARE @Query nvarchar(2000)

SET @Query = N'SELECT Count(*) FROM [dbo].[TOfficialTournamentToGameType] WHERE ' + @Predict

EXEC sp_executesql @Query


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR