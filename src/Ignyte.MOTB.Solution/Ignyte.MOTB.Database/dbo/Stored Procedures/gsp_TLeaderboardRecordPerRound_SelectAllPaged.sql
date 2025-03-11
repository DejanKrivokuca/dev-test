/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TLeaderboardRecordPerRound_SelectAllPaged
						
AUTHOR	:	Ignyte Software © 2011 (DLG 5.0.14.3)
DATE	:	3/10/2025 9:41:37 AM

INPUTS	: 
		@PageSize int
		@PageNumber int
		@OrderByStatement varchar(100)
		

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select the specified number of entries from the specified record number in the table 'TLeaderboardRecordPerRound'
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TLeaderboardRecordPerRound_SelectAllPaged]
@PageSize int = NULL,
@PageNumber int = NULL,
@OrderByStatement varchar(100)= NULL,
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON

-- SELECT all row(s) from the table
DECLARE @Query nvarchar(max);


	
IF(@PageSize IS NULL OR @PageSize = 0 OR @PageNumber IS NULL)
	EXEC gsp_TLeaderboardRecordPerRound_SelectAll @dlgErrorCode=@dlgErrorCode
ELSE IF (@OrderByStatement IS NULL OR @OrderByStatement = '')
	SELECT *, ROW_NUMBER() OVER(ORDER BY (SELECT NULL)) as RowNumber
	FROM [dbo].[TLeaderboardRecordPerRound]
	ORDER BY RowNumber
	OFFSET (@PageNumber - 1) * @PageSize ROWS
	FETCH NEXT @PageSize ROWS ONLY
ELSE
BEGIN
	SET @Query = 
		'SELECT	*, ROW_NUMBER() OVER(ORDER BY '+ @OrderByStatement+') AS RowNumber 
		FROM [dbo].[TLeaderboardRecordPerRound]
		ORDER BY RowNumber
		OFFSET (@PageNumber - 1) * @PageSize ROWS
		FETCH NEXT @PageSize ROWS ONLY'
	
	EXEC sp_executesql @Query,N'@PageNumber int, @PageSize int', @PageNumber=@PageNumber, @PageSize=@PageSize
END


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR