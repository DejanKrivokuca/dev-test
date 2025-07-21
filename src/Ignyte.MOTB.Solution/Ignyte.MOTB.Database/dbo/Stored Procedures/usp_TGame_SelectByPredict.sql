/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : usp_TGame_SelectByPredict
						
AUTHOR	:	Dejan Krivokuca
DATE	:	2025-07-17 18:10:00

INPUTS	: 
		@Predict varchar(2000)

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select row(s) from the table 'TGame' filtered by predict
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[usp_TGame_SelectByPredict]
@Predict varchar(2000),
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON
-- SELECT row(s) from the table
DECLARE @Query nvarchar(max)

SET @Query = N'SELECT * FROM [dbo].[TGame] WHERE ' + @Predict

EXEC sp_executesql @Query

-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR
