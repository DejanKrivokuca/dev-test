/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TBracketSize_SelectAllPaged
						
AUTHOR	:	Ignyte Software © 2011 (DLG 5.0.10.3)
DATE	:	2024-10-23 09:55:20

INPUTS	: 
		@PageSize int
		@PageNumber int
		@OrderByStatement varchar(100)
		

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select the specified number of entries from the specified record number in the table 'TBracketSize'
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TBracketSize_SelectAllPaged]
@PageSize int = NULL,
@PageNumber int = NULL,
@OrderByStatement varchar(100)= NULL,
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON

-- SELECT all row(s) from the table
DECLARE @Query nvarchar(max);


	
IF(@PageSize IS NULL OR @PageSize = 0 OR @PageNumber IS NULL)
	EXEC gsp_TBracketSize_SelectAll @dlgErrorCode=@dlgErrorCode
ELSE IF (@OrderByStatement IS NULL OR @OrderByStatement = '')
	SELECT *, ROW_NUMBER() OVER(ORDER BY (SELECT NULL)) as RowNumber
	FROM [dbo].[TBracketSize]
	ORDER BY RowNumber
	OFFSET (@PageNumber - 1) * @PageSize ROWS
	FETCH NEXT @PageSize ROWS ONLY
ELSE
BEGIN
	SET @Query = 
		'SELECT	*, ROW_NUMBER() OVER(ORDER BY '+ @OrderByStatement+') AS RowNumber 
		FROM [dbo].[TBracketSize]
		ORDER BY RowNumber
		OFFSET (@PageNumber - 1) * @PageSize ROWS
		FETCH NEXT @PageSize ROWS ONLY'
	
	EXEC sp_executesql @Query,N'@PageNumber int, @PageSize int', @PageNumber=@PageNumber, @PageSize=@PageSize
END


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR