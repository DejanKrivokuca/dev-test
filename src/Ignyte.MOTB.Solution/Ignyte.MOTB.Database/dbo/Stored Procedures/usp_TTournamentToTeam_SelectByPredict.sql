/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TTournamentToTeam_SelectByField
						
AUTHOR	:	Dejan Krivokuca
DATE	:	2024-10-21 14:15:00

INPUTS	: 
		@Predict varchar(1000)

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select row(s) from the table 'TTournamentToTeam' filtered by predict
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[usp_TTournamentToTeam_SelectByPredict]
@Predict varchar(1000),
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON
-- SELECT row(s) from the table
DECLARE @Query nvarchar(2000)

SET @Query = N'SELECT * FROM [dbo].[TTournamentToTeam] WHERE ' + @Predict

EXEC sp_executesql @Query

-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR
