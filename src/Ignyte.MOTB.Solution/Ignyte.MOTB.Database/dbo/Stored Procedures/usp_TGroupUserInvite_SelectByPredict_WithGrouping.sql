/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : usp_TGroupUserInvite_SelectByPredict_WithGrouping
						
AUTHOR	:	Dejan Krivokuca
DATE	:	2025-01-24 18:10:00

INPUTS	: 
		@Predict varchar(2000)

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select row(s) from the table 'TGroupUserInvite' filtered by predict
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[usp_TGroupUserInvite_SelectByPredict_WithGrouping]
    @Predict varchar(2000),
    @dlgErrorCode int OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Query nvarchar(max);

    SET @Query = N'
    WITH LatestInvitation AS (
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
            ROW_NUMBER() OVER (PARTITION BY GUI.Email ORDER BY GUI.InvitationDate DESC) AS rn,
			COUNT(*) OVER(PARTITION BY GUI.Email) AS TotalNumber
        FROM [dbo].[TGroupUserInvite] AS GUI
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
        LI.Source
    FROM LatestInvitation LI
    WHERE LI.rn = 1';

    IF (@Predict IS NOT NULL AND LTRIM(RTRIM(@Predict)) <> '')
    BEGIN
        SET @Query += N' AND ' + @Predict;
    END

    PRINT @Query;

    BEGIN TRY
        EXEC sp_executesql @Query;
        SET @dlgErrorCode = 0;
    END TRY
    BEGIN CATCH
        SET @dlgErrorCode = ERROR_NUMBER();
    END CATCH
END
