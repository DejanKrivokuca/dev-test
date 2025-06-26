/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : usp_TBanner_SelectByPredict
						
AUTHOR	:	Igor Jecmenic
DATE	:	2025-06-23 12:35:00

INPUTS	: 
		@Predict varchar(2000)

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select row(s) from the table 'TBanner' filtered by predict
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[usp_TBanner_SelectByPredict]
@Predict varchar(2000),
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON
-- SELECT row(s) from the table
DECLARE @Query nvarchar(max)

SET @Query = N'SELECT * FROM [dbo].[TBanner] WHERE ' + @Predict

EXEC sp_executesql @Query

-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR
