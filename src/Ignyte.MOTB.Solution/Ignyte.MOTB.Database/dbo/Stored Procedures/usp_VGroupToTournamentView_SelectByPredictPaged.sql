/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : usp_VGroupToTournamentView_SelectByPredictPaged
						
AUTHOR	:	Dejan Krivokuca
DATE	:	2025-08-07 21:25:00

INPUTS	: 
		@Predict varchar(2000)		
		@PageSize int
		@PageNumber int
		@OrderByStatement varchar(100)

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select the specified number of entries from the specified record number in the table'VGroupToTournamentView' 
				using the value of the field specified
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[usp_VGroupToTournamentView_SelectByPredictPaged]
@Predict varchar(2000),
@PageSize int,
@PageNumber int,
@OrderByStatement varchar(100),
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON
SET @OrderByStatement = REPLACE(@OrderByStatement,'''','''''')
-- SELECT row(s) from the table
DECLARE @Query nvarchar(max);


IF (@PageSize IS NULL OR @PageSize = 0 OR @PageNumber IS NULL OR @PageNumber = 0)
	EXEC usp_VGroupToTournamentView_SelectByPredict @Predict, @dlgErrorCode
ELSE IF (@OrderByStatement IS NULL OR @OrderByStatement = '')
	BEGIN
	SET @Query = '
		SELECT *, ROW_NUMBER() OVER(ORDER BY (SELECT NULL)) AS RowNumber
		FROM [dbo].[VGroupToTournamentView] WHERE ' + @Predict + '
		ORDER BY RowNumber
		OFFSET (@PageNumber - 1) * @PageSize ROWS
		FETCH NEXT @PageSize ROWS ONLY'

		EXEC sp_executesql @Query,
			N'@PageSize int, @PageNumber int',
			@PageSize = @PageSize,
			@PageNumber = @PageNumber;
	END
ELSE
	BEGIN
	SET @Query = '
		SELECT *, ROW_NUMBER() OVER(ORDER BY '+ @OrderByStatement + ') AS RowNumber
		FROM [dbo].[VGroupToTournamentView] WHERE ' + @Predict + ' 
		ORDER BY RowNumber
		OFFSET (@PageNumber - 1) * @PageSize ROWS
		FETCH NEXT @PageSize ROWS ONLY'

		EXEC sp_executesql @Query,
			N'@PageSize int, @PageNumber int',
			@PageSize = @PageSize,
			@PageNumber = @PageNumber;
	END


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR
