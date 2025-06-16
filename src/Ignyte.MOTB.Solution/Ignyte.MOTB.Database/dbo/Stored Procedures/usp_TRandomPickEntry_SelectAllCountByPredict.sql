/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : usp_TRandomPickEntry_SelectAllCountByPredict
						
AUTHOR	:	Igor Jecmenic
DATE	:	2025-06-06 15:30:00

INPUTS	: 
		@Predict varchar(2000)

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select all rows count from the table 'TRandomPickEntry' 
				filtered by predict value 
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[usp_TRandomPickEntry_SelectAllCountByPredict]
@Predict varchar(2000),
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON
-- SELECT all row(s) count from the table filtered by field value
DECLARE @Query nvarchar(max)

SET @Query = N'SELECT Count(*) FROM [dbo].[TRandomPickEntry] WHERE ' + @Predict

EXEC sp_executesql @Query


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR
