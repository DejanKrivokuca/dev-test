/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_VEntry_SelectByField
						
AUTHOR	:	DEjan Krivokuca
DATE	:	2025-01-09 18:40:00

INPUTS	: 
		@Predict varchar(1000)

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select row(s) from the table 'VEntry' filtered by predict
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[usp_VEntry_SelectByPredict]
@Predict varchar(1000),
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON
-- SELECT row(s) from the table
DECLARE @Query nvarchar(2000)

SET @Query = N'SELECT * FROM [dbo].[VEntry] WHERE ' + @Predict

EXEC sp_executesql @Query

-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR
