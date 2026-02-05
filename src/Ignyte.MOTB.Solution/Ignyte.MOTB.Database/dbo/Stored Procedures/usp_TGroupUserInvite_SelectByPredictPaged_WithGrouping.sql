/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : usp_TGroupUserInvite_SelectByPredictPaged_WithGrouping
						
AUTHOR	:	Dejan Krivokuca
DATE	:	2025-01-24 18:10:00

INPUTS	: 
		@Predict varchar(2000)		
		@PageSize int
		@PageNumber int
		@OrderByStatement varchar(100)

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select the specified number of entries from the specified record number in the table'TGroupUserInvite' 
				using the value of the field specified
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[usp_TGroupUserInvite_SelectByPredictPaged_WithGrouping]
    @Predict varchar(2000) = NULL, -- Postavljanje default vrijednosti na NULL
    @PageSize int = NULL,
    @PageNumber int = NULL,
    @OrderByStatement varchar(100) = NULL,
    @dlgErrorCode int OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @OrderByStatement = REPLACE(@OrderByStatement, '''', '''''');

    DECLARE @Query nvarchar(max);
    DECLARE @WhereClause nvarchar(max) = '';
    DECLARE @Offset int;
    DECLARE @Fetch int;
    DECLARE @OrderBySafe nvarchar(200) = '';

    IF (@PageSize IS NOT NULL AND @PageSize > 0 AND @PageNumber IS NOT NULL AND @PageNumber > 0)
    BEGIN
        SET @Offset = (@PageNumber - 1) * @PageSize;
        SET @Fetch = @PageSize;
    END

    IF (@Predict IS NOT NULL AND LTRIM(RTRIM(@Predict)) <> '')
    BEGIN
        SET @WhereClause = ' AND ' + @Predict;
    END

    IF (@OrderByStatement IS NOT NULL AND LTRIM(RTRIM(@OrderByStatement)) <> '')
    BEGIN
        DECLARE @SortColumn nvarchar(100);
        DECLARE @SortDirection nvarchar(4);

        IF CHARINDEX(' ', @OrderByStatement) > 0
        BEGIN
            SET @SortColumn = LEFT(@OrderByStatement, CHARINDEX(' ', @OrderByStatement) - 1);
            SET @SortDirection = UPPER(RIGHT(@OrderByStatement, LEN(@OrderByStatement) - CHARINDEX(' ', @OrderByStatement)));
        END
        ELSE
        BEGIN
            SET @SortColumn = @OrderByStatement;
            SET @SortDirection = 'ASC'; -- Default smjer sortiranja
        END

        IF @SortDirection NOT IN ('ASC', 'DESC')
        BEGIN
            SET @SortDirection = 'ASC'; -- Default ako je nevažeći
        END

        SET @OrderBySafe = QUOTENAME(@SortColumn) + ' ' + @SortDirection;
    END
    ELSE
    BEGIN
        -- Defaultni ORDER BY
        SET @OrderBySafe = '(SELECT NULL)';
    END

    SET @Query = '
		WITH LatestInvitations AS (
				SELECT 
				GUI.[Key],
				GUI.Email,			
				GUI.TIdentityUserId,
				GUI.TGroupKey,
				GUI.IsAccepted,
				GUI.InvitationDate,			
				GUI.DateAccepted,
				GUI.TStamp,
				GUI.DateCreated,
				GUI.CreatedBy,
				GUI.LastUpdatedBy,
				GUI.Source,
				ROW_NUMBER() OVER(PARTITION BY GUI.Email, GUI.TGroupKey ORDER BY GUI.InvitationDate DESC) AS rn,
				-- MOTB-12691: Count per Email AND TGroupKey, not just Email
				COUNT(*) OVER(PARTITION BY GUI.Email, GUI.TGroupKey) AS TotalNumber
			FROM [TGroupUserInvite] AS GUI
            WHERE GUI.IsAccepted = 0
		)
		SELECT 
			LI.[Key],
			LI.Email,			
			LI.TIdentityUserId,
			LI.TGroupKey,
			LI.IsAccepted,
			LI.InvitationDate,			
			LI.DateAccepted,
			LI.TotalNumber,
			LI.TStamp,
			LI.DateCreated,
			LI.CreatedBy,
			LI.LastUpdatedBy,
			LI.Source,
			ROW_NUMBER() OVER(ORDER BY ' + @OrderBySafe + ') AS RowNumber
		FROM LatestInvitations AS LI
		WHERE LI.rn = 1' + @WhereClause + '
        ORDER BY RowNumber
        ' + CASE 
                WHEN @PageSize IS NOT NULL AND @PageSize > 0 AND @PageNumber IS NOT NULL AND @PageNumber > 0
                THEN 'OFFSET @Offset ROWS FETCH NEXT @Fetch ROWS ONLY'
                ELSE ''
            END;

    DECLARE @ParamDefinition nvarchar(100) = N'@Offset int, @Fetch int';
	
	BEGIN TRY
		IF (@PageSize IS NULL OR @PageSize = 0 OR @PageNumber IS NULL OR @PageNumber = 0)
		BEGIN
			EXEC usp_TGroupUserInvite_SelectByPredict_WithGrouping @Predict, @dlgErrorCode;
		END
		ELSE
		BEGIN
			EXEC sp_executesql @Query,
							   @ParamDefinition,
							   @Offset = @Offset,
							   @Fetch = @Fetch;
		END

		SET @dlgErrorCode = @@ERROR;
	END TRY
    BEGIN CATCH
        SET @dlgErrorCode = ERROR_NUMBER();
        -- Opcionalno: Logiranje greške ili druge radnje
    END CATCH
END
