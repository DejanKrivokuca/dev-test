/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : usp_TConference_SelectAllCountByPredict

AUTHOR	:	Claude Code
DATE	:	2026-02-24

INPUTS	:
		@Predict varchar(1000)

OUTPUTS	:
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select all rows count from the table 'TConference'
				filtered by predict value
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[usp_TConference_SelectAllCountByPredict]
@Predict varchar(1000),
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON
-- SELECT all row(s) count from the table filtered by field value
DECLARE @Query nvarchar(2000)

SET @Query = N'SELECT Count(*) FROM [dbo].[TConference] WHERE ' + @Predict

EXEC sp_executesql @Query


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR
