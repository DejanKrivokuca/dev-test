/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : usp_TPaymentRecord_SelectAllCountByPredict
						
AUTHOR	:	Dejan Krivokuca
DATE	:	2025-04-15 16:50:00

INPUTS	: 
		@Predict varchar(2000)

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select all rows count from the table 'TPaymentRecord' 
				filtered by predict value 
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[usp_TPaymentRecord_SelectAllCountByPredict]
@Predict varchar(2000),
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON
-- SELECT all row(s) count from the table filtered by field value
DECLARE @Query nvarchar(max)

SET @Query = N'SELECT Count(*) FROM [dbo].[TPaymentRecord] WHERE ' + @Predict

EXEC sp_executesql @Query


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR
