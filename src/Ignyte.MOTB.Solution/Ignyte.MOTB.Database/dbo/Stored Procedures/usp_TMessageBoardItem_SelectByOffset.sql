
/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TMessageBoardItem_SelectByPredictOffset
						
AUTHOR	:	Igor Jecmenic
DATE	:	2024-11-19 02:18:00 PM

INPUTS	: 
		@Predict varchar(1000)		
		@Offest int
		@Size int
		@OrderByStatement varchar(100)

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select the specified number of entries from the specified record number in the table'TMessageBoardItem' 
				using the value of the field specified
----------------------------------------------------------------------------------------------------
*/
create PROCEDURE [dbo].[usp_TMessageBoardItem_SelectByOffset]
@Predict varchar(1000),
@Offset int,
@Size int,
@OrderByStatement varchar(100),
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON
SET @OrderByStatement = REPLACE(@OrderByStatement,'''','''''')
-- SELECT row(s) from the table
DECLARE @Query nvarchar(max);


IF (@Size IS NULL OR @Size = 0 OR @Offset IS NULL OR @Offset < 0)
	BEGIN
	SET @Query = 'SELECT TOP 0 * FROM [dbo].[TMessageBoardItem]'
		EXEC sp_executesql @Query
	END
ELSE IF (@OrderByStatement IS NULL OR @OrderByStatement = '')
	BEGIN
	SET @Query = '
		SELECT *
		FROM [dbo].[TMessageBoardItem] WHERE ' + @Predict + '
		ORDER BY [DateTimeSent] ASC
		OFFSET @Offset ROWS
		FETCH NEXT @Size ROWS ONLY'

		EXEC sp_executesql @Query,N'@Offset int, @Size int', @Offset=@Offset, @Size=@Size
	END
ELSE
BEGIN
	SET @Query = '
		SELECT *
		FROM [dbo].[TMessageBoardItem] WHERE ' + @Predict + '
		ORDER BY ' + @OrderByStatement + ' 
		OFFSET @Offset ROWS
		FETCH NEXT @Size ROWS ONLY'

		EXEC sp_executesql @Query,N'@Offset int, @Size int', @Offset=@Offset, @Size=@Size
	END

-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR