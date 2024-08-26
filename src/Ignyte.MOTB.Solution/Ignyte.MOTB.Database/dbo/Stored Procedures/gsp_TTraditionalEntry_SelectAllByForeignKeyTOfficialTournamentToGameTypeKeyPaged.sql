/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TTraditionalEntry_SelectAllByForeignKeyTOfficialTournamentToGameTypeKeyPaged
						
AUTHOR	:	Ignyte Software Inc © 2011 (DLG 5.0.0.8)
DATE	:	8/12/2024 2:32:19 PM

INPUTS	:
		@PageSize int
		@PageNumber int
		@OrderByStatement varchar(100)
		@Key uniqueidentifier 
		
		
OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select a row from the table 'TTraditionalEntry' 
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TTraditionalEntry_SelectAllByForeignKeyTOfficialTournamentToGameTypeKeyPaged]
@PageSize int,
@PageNumber int,
@OrderByStatement varchar(100),
@Key uniqueidentifier ,
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON

SET @OrderByStatement = REPLACE(@OrderByStatement,'''','''''')
DECLARE @Query nvarchar(max);

-- SELECT a row from the table
						
	
IF (@PageSize IS NULL OR @PageSize = 0 OR @PageNumber IS NULL OR @PageNumber = 0)
	EXEC gsp_TTraditionalEntry_SelectAllByForeignKeyTOfficialTournamentToGameTypeKey @Key, @dlgErrorCode
ELSE IF (@OrderByStatement IS NULL OR @OrderByStatement = '')
	SELECT *, ROW_NUMBER() OVER(ORDER BY (SELECT NULL)) as RowNumber
	FROM [dbo].[TTraditionalEntry]
	WHERE [TOfficialTournamentToGameTypeKey] = @Key
	ORDER BY RowNumber
	OFFSET (@PageNumber - 1) * @PageSize ROWS
	FETCH NEXT @PageSize ROWS ONLY
ELSE
	BEGIN
		SET @Query = '
		SELECT *, ROW_NUMBER() OVER(ORDER BY '+ @OrderByStatement +') AS RowNumber
		FROM [dbo].[TTraditionalEntry] 
		WHERE [TOfficialTournamentToGameTypeKey] = @Key
		ORDER BY RowNumber
		OFFSET (@PageNumber - 1) * @PageSize ROWS
		FETCH NEXT @PageSize ROWS ONLY'

		EXEC sp_executesql @Query,
			N'@Key uniqueidentifier ,
 @PageSize int, @PageNumber int',
			@Key = @Key ,
			@PageSize = @PageSize,
			@PageNumber = @PageNumber;
	END
	

-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR