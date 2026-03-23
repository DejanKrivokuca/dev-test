/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : usp_TTeam_SwapTeamInTournament

AUTHOR  : Dejan Krivokuca
DATE    : 2026-03-19

INPUTS  :
        @TournamentKey UNIQUEIDENTIFIER - The tournament to operate on
        @OldTTeamKey UNIQUEIDENTIFIER   - The placeholder team to replace (e.g., "UMBC/HOW")
        @NewTTeamKey UNIQUEIDENTIFIER   - The actual winner team to replace with (e.g., "HOW")

OUTPUTS :
        @dlgErrorCode - The return code indicating if there was an error

DESCRIPTION : Atomically swaps a placeholder team with the actual winner team across:
              - Master bracket games (TGame)
              - All user bracket games (TGame via TTraditionalEntry)
              - Fantasy drafted teams (TFantasyDraftedTeam)
              - RandomPick entries (TRandomPickEntry)
              Handles duplicate constraint in TFantasyDraftedTeam by removing the placeholder
              row when the entry already has the winner team drafted.
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[usp_TTeam_SwapTeamInTournament]
@TournamentKey UNIQUEIDENTIFIER,
@OldTTeamKey UNIQUEIDENTIFIER,
@NewTTeamKey UNIQUEIDENTIFIER,
@dlgErrorCode int OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    -- Guard: swapping a team with itself would cause data loss in the DELETE self-join below
    IF @OldTTeamKey = @NewTTeamKey
    BEGIN
        SET @dlgErrorCode = 0;
        RETURN;
    END;

    BEGIN TRY
        BEGIN TRANSACTION;

        -- ============================================================
        -- Collect all bracket keys: master + user brackets
        -- ============================================================
        DECLARE @MasterBracketKey UNIQUEIDENTIFIER;

        SELECT @MasterBracketKey = MasterTBracketKey
        FROM TTournament
        WHERE [Key] = @TournamentKey;

        IF @MasterBracketKey IS NULL
        BEGIN
            RAISERROR('Tournament not found.', 16, 1);
            RETURN;
        END;

        -- Collect all bracket keys for this tournament (master + user entries)
        CREATE TABLE #BracketKeys (TBracketKey UNIQUEIDENTIFIER);

        -- Master bracket
        INSERT INTO #BracketKeys (TBracketKey)
        VALUES (@MasterBracketKey);

        -- User brackets from Traditional entries
        INSERT INTO #BracketKeys (TBracketKey)
        SELECT DISTINCT TE.TBracketKey
        FROM TTraditionalEntry TE
        JOIN TOfficialTournamentToGameType OTTGT ON OTTGT.[Key] = TE.TOfficialTournamentToGameTypeKey
        WHERE OTTGT.TTournamentKey = @TournamentKey;

        -- User brackets from group-level Traditional entries
        INSERT INTO #BracketKeys (TBracketKey)
        SELECT DISTINCT TE.TBracketKey
        FROM TTraditionalEntry TE
        JOIN TGroupToTournament GT ON GT.[Key] = TE.TGroupToTournamentKey
        WHERE GT.TTournamentKey = @TournamentKey
          AND TE.TBracketKey NOT IN (SELECT TBracketKey FROM #BracketKeys);

        -- ============================================================
        -- STEP 1: Swap team in TGame (all brackets)
        -- ============================================================
        UPDATE TGame
        SET Team1TTeamKey = @NewTTeamKey
        WHERE Team1TTeamKey = @OldTTeamKey
          AND TBracketKey IN (SELECT TBracketKey FROM #BracketKeys);

        UPDATE TGame
        SET Team2TTeamKey = @NewTTeamKey
        WHERE Team2TTeamKey = @OldTTeamKey
          AND TBracketKey IN (SELECT TBracketKey FROM #BracketKeys);

        UPDATE TGame
        SET WinnerTTeamKey = @NewTTeamKey
        WHERE WinnerTTeamKey = @OldTTeamKey
          AND TBracketKey IN (SELECT TBracketKey FROM #BracketKeys);

        -- ============================================================
        -- STEP 2: Swap team in TFantasyDraftedTeam
        -- First delete placeholder rows where entry already has winner
        -- Then update remaining placeholder rows to winner
        -- ============================================================

        -- Collect fantasy entry keys for this tournament
        CREATE TABLE #FantasyEntryKeys (TFantasyEntryKey UNIQUEIDENTIFIER);

        INSERT INTO #FantasyEntryKeys (TFantasyEntryKey)
        SELECT FE.[Key]
        FROM TFantasyEntry FE
        JOIN TOfficialTournamentToGameType OTTGT ON OTTGT.[Key] = FE.TOfficialTournamentToGameTypeKey
        WHERE OTTGT.TTournamentKey = @TournamentKey;

        INSERT INTO #FantasyEntryKeys (TFantasyEntryKey)
        SELECT FE.[Key]
        FROM TFantasyEntry FE
        JOIN TGroupToTournament GT ON GT.[Key] = FE.TGroupToTournamentKey
        WHERE GT.TTournamentKey = @TournamentKey
          AND FE.[Key] NOT IN (SELECT TFantasyEntryKey FROM #FantasyEntryKeys);

        -- Delete placeholder rows where entry already has the winner team (avoid unique constraint violation)
        DELETE FROM TFantasyDraftedTeam
        WHERE TTeamKey = @OldTTeamKey
          AND TFantasyEntryKey IN (SELECT TFantasyEntryKey FROM #FantasyEntryKeys)
          AND TFantasyEntryKey IN (
              SELECT TFantasyEntryKey FROM TFantasyDraftedTeam WHERE TTeamKey = @NewTTeamKey
          );

        -- Update remaining placeholder rows to winner
        UPDATE TFantasyDraftedTeam
        SET TTeamKey = @NewTTeamKey
        WHERE TTeamKey = @OldTTeamKey
          AND TFantasyEntryKey IN (SELECT TFantasyEntryKey FROM #FantasyEntryKeys);

        -- ============================================================
        -- STEP 3: Swap team in TRandomPickEntry
        -- ============================================================

        -- Update via Official tournament link
        UPDATE RPE
        SET RPE.TTeamKey = @NewTTeamKey
        FROM TRandomPickEntry RPE
        JOIN TOfficialTournamentToGameType OTTGT ON OTTGT.[Key] = RPE.TOfficialTournamentToGameTypeKey
        WHERE OTTGT.TTournamentKey = @TournamentKey
          AND RPE.TTeamKey = @OldTTeamKey;

        -- Update via Group tournament link
        UPDATE RPE
        SET RPE.TTeamKey = @NewTTeamKey
        FROM TRandomPickEntry RPE
        JOIN TGroupToTournament GT ON GT.[Key] = RPE.TGroupToTournamentKey
        WHERE GT.TTournamentKey = @TournamentKey
          AND RPE.TTeamKey = @OldTTeamKey;

        -- ============================================================
        -- Cleanup
        -- ============================================================
        DROP TABLE #BracketKeys;
        DROP TABLE #FantasyEntryKeys;

        COMMIT TRANSACTION;

        SET @dlgErrorCode = 0;

    END TRY
    BEGIN CATCH
        IF OBJECT_ID('tempdb..#BracketKeys') IS NOT NULL
            DROP TABLE #BracketKeys;
        IF OBJECT_ID('tempdb..#FantasyEntryKeys') IS NOT NULL
            DROP TABLE #FantasyEntryKeys;

        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        SET @dlgErrorCode = ERROR_NUMBER();

        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        DECLARE @ErrorSeverity INT = ERROR_SEVERITY();
        DECLARE @ErrorState INT = ERROR_STATE();

        RAISERROR(@ErrorMessage, @ErrorSeverity, @ErrorState);
    END CATCH;
END
