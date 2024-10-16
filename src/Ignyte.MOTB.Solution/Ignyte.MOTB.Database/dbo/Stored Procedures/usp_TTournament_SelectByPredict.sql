/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TTournament_SelectByField
						
AUTHOR	:	Dejan Krivokuca
DATE	:	2024-10-11 14:25:00

INPUTS	: 
		@Predict varchar(1000)

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select row(s) from the table 'TTournament' filtered by predict
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[usp_TTournament_SelectByPredict]
@Predict varchar(1000),
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON
-- SELECT row(s) from the table
DECLARE @Query nvarchar(2000)

SET @Query = N'SELECT * FROM [dbo].[TTournament] WHERE ' + @Predict

EXEC sp_executesql @Query

-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR