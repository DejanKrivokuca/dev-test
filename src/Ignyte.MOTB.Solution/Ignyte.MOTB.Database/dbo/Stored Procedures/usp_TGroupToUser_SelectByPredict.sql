/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : usp_TGroupToUser_SelectByPredict
						
AUTHOR	:	Dejan Krivokuca
DATE	:	2025-01-23 20:20:00

INPUTS	: 
		@Predict varchar(2000)

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select row(s) from the table 'TGroupToUser' filtered by predict
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[usp_TGroupToUser_SelectByPredict]
@Predict varchar(2000),
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON
-- SELECT row(s) from the table
DECLARE @Query nvarchar(max)

SET @Query = N'SELECT * FROM [dbo].[TGroupToUser] WHERE ' + @Predict

EXEC sp_executesql @Query

-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR
