CREATE VIEW [dbo].[VGroupToTournamentView] AS
    WITH EntryCounts AS (
    SELECT
    e.TGroupToTournamentKey,
    COUNT(DISTINCT e.CreatedBy) AS Players,
    COUNT(*) AS TotalEntries
    FROM (
    SELECT TGroupToTournamentKey, CreatedBy FROM TFantasyEntry
    UNION ALL
    SELECT TGroupToTournamentKey, CreatedBy FROM TTraditionalEntry
    UNION ALL
    SELECT TGroupToTournamentKey, CreatedBy FROM TRandomPickEntry
) e
    GROUP BY e.TGroupToTournamentKey
)
SELECT
    tgtt.[Key],
    tgtt.TGroupKey,
    tgtt.TTournamentKey,
    tgtt.TGameTypeKey,
    tgtt.TMessageBoard,
    tg.LeaderTIdentityUserId,
    tgtt.MaxEntriesPerPlayer,
    tgtt.IncludesPrizePool,
    tgtt.EntryPaymentMethod,
    tgtt.EntryPrice,
    tg.[Name] AS GroupName,
    tt.[Name] AS TournamentName,
    ISNULL(ec.Players, 0) AS Players,
    ISNULL(ec.TotalEntries, 0) AS TotalEntries,
    tgt.[Name] AS GameTypeName,
    tg.IsOfficial,
    tg.IsPublic,
    tg.IsSystem,
    tt.DateTimeStart AS TournamentDateTimeStart,
    CAST(
    CASE
    WHEN GETDATE() > tt.DateTimeStart THEN 1
    ELSE 0
    END
    AS bit) AS IsTournamentStarted,
    tgtt.TStamp,
    tgtt.DateCreated,
    tgtt.CreatedBy,
    tgtt.LastUpdatedBy,
    tgtt.Source
FROM TGroupToTournament tgtt
    JOIN TGroup tg ON tgtt.TGroupKey = tg.[Key]
    JOIN TTournament tt ON tgtt.TTournamentKey = tt.[Key]
    LEFT JOIN TGameType tgt ON tgt.[Key] = tgtt.TGameTypeKey
    LEFT JOIN EntryCounts ec ON ec.TGroupToTournamentKey = tgtt.[Key];
