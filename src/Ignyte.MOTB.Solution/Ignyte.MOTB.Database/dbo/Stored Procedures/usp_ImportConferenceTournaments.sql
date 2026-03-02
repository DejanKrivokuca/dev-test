CREATE PROCEDURE [dbo].[usp_ImportConferenceTournaments]
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @BasketballSportKey UNIQUEIDENTIFIER;
    DECLARE @Year INT = 2026;
    DECLARE @YearStr VARCHAR(10) = '2026';
    DECLARE @ConferencesInserted INT = 0;
    DECLARE @TeamsInserted INT = 0;
    DECLARE @TeamsUpdated INT = 0;
    DECLARE @TournamentsCreated INT = 0;
    DECLARE @TournamentToTeamsCreated INT = 0;
    DECLARE @OfficialGameTypesCreated INT = 0;
    DECLARE @GroupToTournamentsCreated INT = 0;
    DECLARE @BannersCreated INT = 0;
    DECLARE @SystemGroupKey UNIQUEIDENTIFIER;

    -- Get the Basketball sport key
    SELECT @BasketballSportKey = [Key] FROM dbo.TSport WHERE [Name] = 'Basketball';

    IF @BasketballSportKey IS NULL
    BEGIN
        RAISERROR('Basketball sport not found in TSport table.', 16, 1);
        RETURN;
    END;

    -- Get the System Group key
    SELECT @SystemGroupKey = [Key] FROM dbo.TGroup WHERE IsSystem = 1;

    IF @SystemGroupKey IS NULL
    BEGIN
        RAISERROR('System Group not found in TGroup table.', 16, 1);
        RETURN;
    END;

    BEGIN TRY
        BEGIN TRANSACTION;

        -- ============================================================
        -- STEP 1: Import Conferences
        -- ============================================================
        INSERT INTO dbo.TConference ([TSportKey], [Name], [Abbreviation], [Category], [DataCollectorId], [CreatedBy])
        SELECT
            @BasketballSportKey,
            c.[Name],
            c.[Abbreviation],
            c.[Category],
            CAST(c.[EspnId] AS NVARCHAR(50)),
            'usp_ImportConferenceTournaments'
        FROM [TournamentCollector].[dbo].[Conferences] c
        WHERE NOT EXISTS (
            SELECT 1 FROM dbo.TConference mc
            WHERE mc.[Name] = c.[Name] AND mc.[TSportKey] = @BasketballSportKey
        );

        SET @ConferencesInserted = @@ROWCOUNT;

        -- Update existing conferences with DataCollectorId if not set
        UPDATE mc
        SET mc.[DataCollectorId] = CAST(c.[EspnId] AS NVARCHAR(50)),
            mc.[LastUpdatedBy] = 'usp_ImportConferenceTournaments'
        FROM dbo.TConference mc
        INNER JOIN [TournamentCollector].[dbo].[Conferences] c ON mc.[Name] = c.[Name]
        WHERE mc.[TSportKey] = @BasketballSportKey
          AND (mc.[DataCollectorId] IS NULL OR mc.[DataCollectorId] = '');

        -- ============================================================
        -- STEP 2: Import/Update Teams
        -- ============================================================

        -- Insert new teams that don't exist yet (match by Name)
        INSERT INTO dbo.TTeam ([Name], [ShortName], [Icon], [DataCollectorId], [CreatedBy])
        SELECT
            t.[Name],
            COALESCE(t.[Mascot], LEFT(t.[Name], 25)),
            t.[LogoUrl],
            CAST(t.[EspnId] AS NVARCHAR(50)),
            'usp_ImportConferenceTournaments'
        FROM [TournamentCollector].[dbo].[Teams] t
        WHERE NOT EXISTS (
            SELECT 1 FROM dbo.TTeam mt WHERE mt.[Name] = t.[Name]
        );

        SET @TeamsInserted = @@ROWCOUNT;

        -- Update existing teams with logo if they don't have one
        UPDATE mt
        SET mt.[Icon] = t.[LogoUrl],
            mt.[LastUpdatedBy] = 'usp_ImportConferenceTournaments'
        FROM dbo.TTeam mt
        INNER JOIN [TournamentCollector].[dbo].[Teams] t ON mt.[Name] = t.[Name]
        WHERE (mt.[Icon] IS NULL OR mt.[Icon] = '')
          AND t.[LogoUrl] IS NOT NULL
          AND t.[LogoUrl] <> '';

        SET @TeamsUpdated = @@ROWCOUNT;

        -- Update existing teams with DataCollectorId if not set
        UPDATE mt
        SET mt.[DataCollectorId] = CAST(t.[EspnId] AS NVARCHAR(50)),
            mt.[LastUpdatedBy] = 'usp_ImportConferenceTournaments'
        FROM dbo.TTeam mt
        INNER JOIN [TournamentCollector].[dbo].[Teams] t ON mt.[Name] = t.[Name]
        WHERE (mt.[DataCollectorId] IS NULL OR mt.[DataCollectorId] = '');

        -- ============================================================
        -- STEP 3: Create Tournament records (one per conference bracket tournament)
        -- Uses a temp table to pre-generate TBracket keys and parse dates
        -- ============================================================

        -- Build a mapping of BracketTournaments to new TBracket keys with parsed dates
        CREATE TABLE #TournamentMapping (
            BracketTournamentId INT,
            Name NVARCHAR(200),
            NewBracketKey UNIQUEIDENTIFIER DEFAULT NEWID(),
            BracketSize INT,
            StartDate DATETIME2,
            EndDate DATETIME2
        );

        INSERT INTO #TournamentMapping (BracketTournamentId, Name, BracketSize, StartDate, EndDate)
        SELECT
            bt.[Id],
            bt.[Name],
            POWER(2, bt.[Rounds]),
            DATETIMEFROMPARTS(@Year, 3, dates.StartDay, 0, 0, 0, 0),
            DATETIMEFROMPARTS(@Year, 3, dates.EndDay, 23, 59, 59, 0)
        FROM [TournamentCollector].[dbo].[BracketTournaments] bt
        CROSS APPLY (
            SELECT
                MIN(CAST(LTRIM(RTRIM(value)) AS INT)) AS StartDay,
                MAX(CAST(LTRIM(RTRIM(value)) AS INT)) AS EndDay
            FROM STRING_SPLIT(
                REPLACE(REPLACE(REPLACE(bt.[Dates], 'March ', ''), ',', ' '), '-', ' '),
                ' '
            )
            WHERE LTRIM(RTRIM(value)) <> ''
              AND TRY_CAST(LTRIM(RTRIM(value)) AS INT) IS NOT NULL
        ) dates
        WHERE bt.[Season] = @YearStr
          AND bt.[ConferenceId] IS NOT NULL
          AND NOT EXISTS (
            SELECT 1 FROM dbo.TTournament mt
            WHERE mt.[Name] = bt.[Name] AND mt.[Year] = @Year
          );

        -- Create a TBracket row for each tournament
        INSERT INTO dbo.TBracket ([Key], [IsCompleted], [CreatedBy])
        SELECT
            tm.NewBracketKey,
            0,
            'usp_ImportConferenceTournaments'
        FROM #TournamentMapping tm;

        -- Create TTournament rows referencing the new TBracket keys
        INSERT INTO dbo.TTournament (
            [TSportKey], [MasterTBracketKey], [TBracketSizeKey],
            [Name], [Year], [DateTimeStart], [DateTimeEnd],
            [EntryStartDateTime], [EntryEndDateTime],
            [IsPublished], [CreatedBy]
        )
        SELECT
            @BasketballSportKey,
            tm.NewBracketKey,
            bs.[Key],
            tm.Name,
            @Year,
            tm.StartDate,
            tm.EndDate,
            DATEADD(DAY, -3, tm.StartDate),   -- EntryStartDateTime (3 days before tournament)
            DATEADD(SECOND, -1, tm.StartDate), -- EntryEndDateTime (end of day before tournament)
            0,                                 -- IsPublished (unpublished until admin publishes)
            'usp_ImportConferenceTournaments'
        FROM #TournamentMapping tm
        INNER JOIN dbo.TBracketSize bs ON bs.[Size] = tm.BracketSize;

        SET @TournamentsCreated = @@ROWCOUNT;

        -- ============================================================
        -- STEP 4: Create TTournamentToTeam records
        -- Teams are derived from Standings (BracketGames may not be populated yet)
        -- Seeds are derived from conference record ranking
        -- ============================================================
        ;WITH SeededTeams AS (
            SELECT
                s.TeamId,
                s.ConferenceId,
                s.OverallWins,
                s.OverallLosses,
                s.ConferenceWins,
                s.ConferenceLosses,
                ROW_NUMBER() OVER (
                    PARTITION BY s.ConferenceId
                    ORDER BY s.ConferenceWins DESC, s.OverallWins DESC
                ) AS Seed
            FROM [TournamentCollector].[dbo].[Standings] s
            WHERE s.[Season] = @YearStr
        )
        INSERT INTO dbo.TTournamentToTeam (
            [TTournamentKey], [TTeamKey], [TConferenceKey],
            [Conference], [OverallRecord], [ConferenceRecord],
            [Seed], [FantasyValue], [LastUpdatedBy], [CreatedBy]
        )
        SELECT
            mt.[Key],                    -- TTournamentKey
            mteam.[Key],                 -- TTeamKey
            mc.[Key],                    -- TConferenceKey
            tc_conf.[Name],              -- Conference (string, backward compat)
            CAST(st.OverallWins AS VARCHAR) + '-' + CAST(st.OverallLosses AS VARCHAR),
            CAST(st.ConferenceWins AS VARCHAR) + '-' + CAST(st.ConferenceLosses AS VARCHAR),
            st.Seed,                     -- Seed from conference record ranking
            0,                           -- FantasyValue (default)
            'usp_ImportConferenceTournaments',
            'usp_ImportConferenceTournaments'
        FROM [TournamentCollector].[dbo].[BracketTournaments] bt
        INNER JOIN [TournamentCollector].[dbo].[Conferences] tc_conf ON tc_conf.[Id] = bt.[ConferenceId]
        INNER JOIN SeededTeams st ON st.ConferenceId = bt.[ConferenceId]
        INNER JOIN [TournamentCollector].[dbo].[Teams] tc_team ON tc_team.[Id] = st.TeamId
        INNER JOIN dbo.TTournament mt ON mt.[Name] = bt.[Name] AND mt.[Year] = @Year
        INNER JOIN dbo.TTeam mteam ON mteam.[Name] = tc_team.[Name]
        INNER JOIN dbo.TConference mc ON mc.[Name] = tc_conf.[Name] AND mc.[TSportKey] = @BasketballSportKey
        WHERE bt.[Season] = @YearStr
          AND bt.[ConferenceId] IS NOT NULL
          AND NOT EXISTS (
            SELECT 1 FROM dbo.TTournamentToTeam mtt
            WHERE mtt.[TTournamentKey] = mt.[Key] AND mtt.[TTeamKey] = mteam.[Key]
          );

        SET @TournamentToTeamsCreated = @@ROWCOUNT;

        -- ============================================================
        -- STEP 5: Create TOfficialTournamentToGameType records
        -- For each newly created tournament x each game type,
        -- create a TMessageBoard + TOfficialTournamentToGameType
        -- ============================================================

        -- Build cross join of new tournaments x all game types
        CREATE TABLE #OfficialGameTypeMapping (
            TTournamentKey UNIQUEIDENTIFIER,
            TGameTypeKey UNIQUEIDENTIFIER,
            IsPlayableOfficially BIT,
            IsPlayableByGroup BIT,
            NewMessageBoardKey UNIQUEIDENTIFIER DEFAULT NEWID()
        );

        INSERT INTO #OfficialGameTypeMapping (TTournamentKey, TGameTypeKey, IsPlayableOfficially, IsPlayableByGroup)
        SELECT
            mt.[Key],
            gt.[Key],
            gt.[IsPlayableOfficially],
            gt.[IsPlayableByGroup]
        FROM [TournamentCollector].[dbo].[BracketTournaments] bt
        INNER JOIN dbo.TTournament mt ON mt.[Name] = bt.[Name] AND mt.[Year] = @Year
        CROSS JOIN dbo.TGameType gt
        WHERE bt.[Season] = @YearStr
          AND bt.[ConferenceId] IS NOT NULL
          AND NOT EXISTS (
            SELECT 1 FROM dbo.TOfficialTournamentToGameType ogt
            WHERE ogt.[TTournamentKey] = mt.[Key] AND ogt.[TGameTypeKey] = gt.[Key]
        );

        -- Create TMessageBoard rows for official game types
        INSERT INTO dbo.TMessageBoard ([Key], [CreatedBy])
        SELECT
            ogm.NewMessageBoardKey,
            'usp_ImportConferenceTournaments'
        FROM #OfficialGameTypeMapping ogm;

        -- Create TOfficialTournamentToGameType rows
        INSERT INTO dbo.TOfficialTournamentToGameType (
            [TTournamentKey], [TGameTypeKey], [TMessageBoard],
            [Prizepool], [FantasySalaryCup], [ShowTeamRecords], [MaxSpinCount],
            [IsPlayableOfficially], [IsPlayableByGroup], [CreatedBy]
        )
        SELECT
            ogm.TTournamentKey,
            ogm.TGameTypeKey,
            ogm.NewMessageBoardKey,
            0,              -- Prizepool
            0,              -- FantasySalaryCup
            1,              -- ShowTeamRecords
            1,              -- MaxSpinCount
            ogm.IsPlayableOfficially,
            ogm.IsPlayableByGroup,
            'usp_ImportConferenceTournaments'
        FROM #OfficialGameTypeMapping ogm;

        SET @OfficialGameTypesCreated = @@ROWCOUNT;

        -- ============================================================
        -- STEP 6: Create TGroupToTournament records (System Group)
        -- For each newly created tournament x each game type,
        -- create a TMessageBoard + TGroupToTournament for the System Group
        -- ============================================================

        -- Build cross join of new tournaments x all game types for group linkage
        CREATE TABLE #GroupToTournamentMapping (
            TTournamentKey UNIQUEIDENTIFIER,
            TGameTypeKey UNIQUEIDENTIFIER,
            NewMessageBoardKey UNIQUEIDENTIFIER DEFAULT NEWID()
        );

        INSERT INTO #GroupToTournamentMapping (TTournamentKey, TGameTypeKey)
        SELECT
            mt.[Key],
            gt.[Key]
        FROM [TournamentCollector].[dbo].[BracketTournaments] bt
        INNER JOIN dbo.TTournament mt ON mt.[Name] = bt.[Name] AND mt.[Year] = @Year
        CROSS JOIN dbo.TGameType gt
        WHERE bt.[Season] = @YearStr
          AND bt.[ConferenceId] IS NOT NULL
          AND NOT EXISTS (
            SELECT 1 FROM dbo.TGroupToTournament gtt
            WHERE gtt.[TGroupKey] = @SystemGroupKey
              AND gtt.[TTournamentKey] = mt.[Key]
              AND gtt.[TGameTypeKey] = gt.[Key]
        );

        -- Create TMessageBoard rows for group-to-tournament links
        INSERT INTO dbo.TMessageBoard ([Key], [CreatedBy])
        SELECT
            gtm.NewMessageBoardKey,
            'usp_ImportConferenceTournaments'
        FROM #GroupToTournamentMapping gtm;

        -- Create TGroupToTournament rows
        INSERT INTO dbo.TGroupToTournament (
            [TGroupKey], [TTournamentKey], [TGameTypeKey], [TMessageBoard],
            [MaxEntriesPerPlayer], [IncludesPrizePool],
            [EntryPaymentMethod], [EntryPrice], [CreatedBy]
        )
        SELECT
            @SystemGroupKey,
            gtm.TTournamentKey,
            gtm.TGameTypeKey,
            gtm.NewMessageBoardKey,
            1,              -- MaxEntriesPerPlayer
            0,              -- IncludesPrizePool
            'Official',     -- EntryPaymentMethod
            0.00,           -- EntryPrice
            'usp_ImportConferenceTournaments'
        FROM #GroupToTournamentMapping gtm;

        SET @GroupToTournamentsCreated = @@ROWCOUNT;

        -- ============================================================
        -- STEP 7: Create TBanner records for each conference tournament
        -- ============================================================
        ;WITH BannerData AS (
            SELECT
                -- Clean title: remove "Conference", "Tournament", season patterns, collapse spaces, trim
                LTRIM(RTRIM(
                    REPLACE(REPLACE(
                        REPLACE(REPLACE(REPLACE(REPLACE(bt.[Name],
                            'Conference', ''),
                            'Tournament', ''),
                            '2025-26', ''),
                            '2025-2026', ''),
                        '  ', ' '),
                    '  ', ' ')
                )) AS CleanedTitle,
                bt.[Dates],
                bt.[Location],
                bt.[ConferenceId],
                mt.[Key] AS TournamentKey
            FROM [TournamentCollector].[dbo].[BracketTournaments] bt
            INNER JOIN dbo.TTournament mt ON mt.[Name] = bt.[Name] AND mt.[Year] = @Year
            WHERE bt.[Season] = @YearStr
              AND bt.[ConferenceId] IS NOT NULL
        )
        INSERT INTO dbo.TBanner (
            [Title], [Description], [ImageUrl], [ButtonUrl], [ButtonText],
            [IsActive], [ViewOrderIndex], [CSSClass], [CreatedBy]
        )
        SELECT
            bd.CleanedTitle,
            'Conference Tournament | ' + bd.[Dates] + ' | ' + bd.[Location] + ' | Pool prize $1000',
            'ncaa/2026/banner-basketball-2026-' + LOWER(REPLACE(bd.CleanedTitle, ' ', '-')) + '.jpg',
            'tournamentbracket/view/' + CAST(bd.TournamentKey AS VARCHAR(36)),
            'More Info',
            0,
            bd.[ConferenceId],
            'banner-basketball-2026',
            'usp_ImportConferenceTournaments'
        FROM BannerData bd
        WHERE NOT EXISTS (
            SELECT 1 FROM dbo.TBanner b
            WHERE b.[Title] = bd.CleanedTitle
        );

        SET @BannersCreated = @@ROWCOUNT;

        DROP TABLE #OfficialGameTypeMapping;
        DROP TABLE #GroupToTournamentMapping;
        DROP TABLE #TournamentMapping;

        COMMIT TRANSACTION;

        -- Print summary
        PRINT 'Import completed successfully.';
        PRINT 'Conferences inserted: ' + CAST(@ConferencesInserted AS VARCHAR(10));
        PRINT 'Teams inserted: ' + CAST(@TeamsInserted AS VARCHAR(10));
        PRINT 'Teams updated (logo): ' + CAST(@TeamsUpdated AS VARCHAR(10));
        PRINT 'Tournaments created: ' + CAST(@TournamentsCreated AS VARCHAR(10));
        PRINT 'Tournament-to-Team records: ' + CAST(@TournamentToTeamsCreated AS VARCHAR(10));
        PRINT 'Official game types created: ' + CAST(@OfficialGameTypesCreated AS VARCHAR(10));
        PRINT 'Group-to-Tournament records: ' + CAST(@GroupToTournamentsCreated AS VARCHAR(10));
        PRINT 'Banners created: ' + CAST(@BannersCreated AS VARCHAR(10));

    END TRY
    BEGIN CATCH
        IF OBJECT_ID('tempdb..#GroupToTournamentMapping') IS NOT NULL
            DROP TABLE #GroupToTournamentMapping;
        IF OBJECT_ID('tempdb..#OfficialGameTypeMapping') IS NOT NULL
            DROP TABLE #OfficialGameTypeMapping;
        IF OBJECT_ID('tempdb..#TournamentMapping') IS NOT NULL
            DROP TABLE #TournamentMapping;

        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        DECLARE @ErrorSeverity INT = ERROR_SEVERITY();
        DECLARE @ErrorState INT = ERROR_STATE();

        RAISERROR(@ErrorMessage, @ErrorSeverity, @ErrorState);
    END CATCH;
END;
