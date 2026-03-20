using Ignyte.MOTB.DataAccess.DataSync;
using Ignyte.MOTB.DataAccess.SharedConstants;
using Ignyte.MOTB.DataLayer;
using Microsoft.EntityFrameworkCore;

namespace Ignyte.MOTB.DataLayer.DataSync;

public class DataSyncDal(TournamentCollectorDbContext tcDb) : IDataSyncDal
{
    // Basketball sport key - used to filter MOTB conferences
    private static readonly Guid BasketballSportKey = EntityConstants.Sports.Basketball;

    #region Conferences

    public async Task<DataSyncPreviewDTO<ConferenceSyncItemDTO>> PreviewConferenceSyncAsync(string season)
    {
        var tcConferences = await tcDb.Conferences.ToListAsync();
        var motbConferences = await TConference.SelectAllByForeignKeyTSportKeyAsync(BasketballSportKey);

        var items = new List<ConferenceSyncItemDTO>();

        foreach (var tc in tcConferences)
        {
            var motb = motbConferences.FirstOrDefault(m =>
                !string.IsNullOrEmpty(m.DataCollectorId) &&
                m.DataCollectorId == tc.EspnId)
                ?? motbConferences.FirstOrDefault(m =>
                    string.Equals(m.Name, tc.Name, StringComparison.OrdinalIgnoreCase));

            var status = SyncStatus.New;
            if (motb != null)
            {
                var needsUpdate =
                    !string.Equals(motb.Abbreviation ?? "", tc.Abbreviation, StringComparison.Ordinal) ||
                    !string.Equals(motb.Category ?? "", tc.Category, StringComparison.Ordinal) ||
                    string.IsNullOrEmpty(motb.DataCollectorId);
                status = needsUpdate ? SyncStatus.Updated : SyncStatus.Unchanged;
            }

            items.Add(new ConferenceSyncItemDTO
            {
                SourceName = tc.Name,
                SourceAbbreviation = tc.Abbreviation,
                SourceCategory = tc.Category,
                SourceEspnId = tc.EspnId,
                MotbKey = motb?.Key,
                MotbName = motb?.Name ?? "",
                Status = status
            });
        }

        return new DataSyncPreviewDTO<ConferenceSyncItemDTO>
        {
            NewCount = items.Count(i => i.Status == SyncStatus.New),
            UpdatedCount = items.Count(i => i.Status == SyncStatus.Updated),
            UnchangedCount = items.Count(i => i.Status == SyncStatus.Unchanged),
            Items = items
        };
    }

    public async Task<SyncResultDTO> ExecuteConferenceSyncAsync(string season)
    {
        var tcConferences = await tcDb.Conferences.ToListAsync();
        var motbConferences = await TConference.SelectAllByForeignKeyTSportKeyAsync(BasketballSportKey);
        int inserted = 0, updated = 0;

        foreach (var tc in tcConferences)
        {
            var motb = motbConferences.FirstOrDefault(m =>
                !string.IsNullOrEmpty(m.DataCollectorId) &&
                m.DataCollectorId == tc.EspnId)
                ?? motbConferences.FirstOrDefault(m =>
                    string.Equals(m.Name, tc.Name, StringComparison.OrdinalIgnoreCase));

            if (motb == null)
            {
                var newConf = new TConference
                {
                    TSportKey = BasketballSportKey,
                    Name = tc.Name,
                    Abbreviation = tc.Abbreviation,
                    Category = tc.Category,
                    DataCollectorId = tc.EspnId,
                    Source = "TournamentCollector"
                };
                await newConf.InsertAsync();
                inserted++;
            }
            else
            {
                var needsUpdate =
                    !string.Equals(motb.Abbreviation ?? "", tc.Abbreviation, StringComparison.Ordinal) ||
                    !string.Equals(motb.Category ?? "", tc.Category, StringComparison.Ordinal) ||
                    string.IsNullOrEmpty(motb.DataCollectorId);

                if (needsUpdate)
                {
                    motb.Abbreviation = tc.Abbreviation;
                    motb.Category = tc.Category;
                    motb.DataCollectorId = tc.EspnId;
                    motb.Source = "TournamentCollector";
                    await motb.UpdateAsync();
                    updated++;
                }
            }
        }

        return new SyncResultDTO
        {
            InsertedCount = inserted,
            UpdatedCount = updated,
            Message = $"Conferences sync complete. Inserted: {inserted}, Updated: {updated}."
        };
    }

    #endregion

    #region Teams

    public async Task<DataSyncPreviewDTO<TeamSyncItemDTO>> PreviewTeamSyncAsync(string season)
    {
        var tcTeams = await tcDb.Teams.Include(t => t.Conference).ToListAsync();
        var motbTeams = await TTeam.SelectAllAsync();

        var items = new List<TeamSyncItemDTO>();

        foreach (var tc in tcTeams)
        {
            var motb = motbTeams.FirstOrDefault(m =>
                !string.IsNullOrEmpty(m.DataCollectorId) &&
                m.DataCollectorId == tc.EspnId)
                ?? motbTeams.FirstOrDefault(m =>
                    string.Equals(m.Name, tc.Name, StringComparison.OrdinalIgnoreCase));

            var status = SyncStatus.New;
            if (motb != null)
            {
                var needsUpdate =
                    (string.IsNullOrEmpty(motb.Icon) && !string.IsNullOrEmpty(tc.LogoUrl)) ||
                    string.IsNullOrEmpty(motb.DataCollectorId);
                status = needsUpdate ? SyncStatus.Updated : SyncStatus.Unchanged;
            }

            items.Add(new TeamSyncItemDTO
            {
                SourceName = tc.Name,
                SourceEspnId = tc.EspnId,
                SourceLogoUrl = tc.LogoUrl,
                SourceConference = tc.Conference?.Name ?? "",
                MotbKey = motb?.Key,
                MotbName = motb?.Name ?? "",
                Status = status
            });
        }

        return new DataSyncPreviewDTO<TeamSyncItemDTO>
        {
            NewCount = items.Count(i => i.Status == SyncStatus.New),
            UpdatedCount = items.Count(i => i.Status == SyncStatus.Updated),
            UnchangedCount = items.Count(i => i.Status == SyncStatus.Unchanged),
            Items = items
        };
    }

    public async Task<SyncResultDTO> ExecuteTeamSyncAsync(string season)
    {
        var tcTeams = await tcDb.Teams.Include(t => t.Conference).ToListAsync();
        var motbTeams = await TTeam.SelectAllAsync();
        int inserted = 0, updated = 0;

        foreach (var tc in tcTeams)
        {
            var motb = motbTeams.FirstOrDefault(m =>
                !string.IsNullOrEmpty(m.DataCollectorId) &&
                m.DataCollectorId == tc.EspnId)
                ?? motbTeams.FirstOrDefault(m =>
                    string.Equals(m.Name, tc.Name, StringComparison.OrdinalIgnoreCase));

            if (motb == null)
            {
                var newTeam = new TTeam
                {
                    Name = tc.Name,
                    ShortName = tc.Name,
                    Icon = tc.LogoUrl ?? "",
                    DataCollectorId = tc.EspnId,
                    Source = "TournamentCollector"
                };
                await newTeam.InsertAsync();
                inserted++;
            }
            else
            {
                var needsUpdate =
                    (string.IsNullOrEmpty(motb.Icon) && !string.IsNullOrEmpty(tc.LogoUrl)) ||
                    string.IsNullOrEmpty(motb.DataCollectorId);

                if (needsUpdate)
                {
                    if (string.IsNullOrEmpty(motb.Icon) && !string.IsNullOrEmpty(tc.LogoUrl))
                        motb.Icon = tc.LogoUrl;
                    motb.DataCollectorId = tc.EspnId;
                    motb.Source = "TournamentCollector";
                    await motb.UpdateAsync();
                    updated++;
                }
            }
        }

        return new SyncResultDTO
        {
            InsertedCount = inserted,
            UpdatedCount = updated,
            Message = $"Teams sync complete. Inserted: {inserted}, Updated: {updated}."
        };
    }

    #endregion

    #region Games

    public async Task<DataSyncPreviewDTO<GameSyncItemDTO>> PreviewGameSyncAsync(string season)
    {
        // Load TC tournament games — TC stores the ending year (e.g. "2026") not "2025-26"
        var tcSeason = ParseTcSeason(season);
        var tcGames = await tcDb.Games
            .Include(g => g.HomeTeam)
            .Include(g => g.AwayTeam)
            .Where(g => g.CompetitionTypeId == "6" && g.Season == tcSeason)
            .ToListAsync();

        // Load MOTB data
        var motbTournaments = await TTournament.SelectAllAsync();
        var motbTeams = await TTeam.SelectAllAsync();
        var seasonYear = ParseSeasonYear(season);

        // Build ESPN ID → MOTB team lookup
        var espnIdToTeam = new Dictionary<string, TTeam>();
        foreach (var t in motbTeams)
        {
            if (!string.IsNullOrEmpty(t.DataCollectorId))
                espnIdToTeam.TryAdd(t.DataCollectorId, t);
        }

        // Build bracketKey → tournamentName lookup from season tournaments
        var seasonTournaments = motbTournaments.Where(t => t.Year == seasonYear).ToList();
        var bracketToTournamentName = new Dictionary<Guid, string>();
        foreach (var tournament in seasonTournaments)
        {
            bracketToTournamentName.TryAdd(tournament.MasterTBracketKey, tournament.Name);
        }

        // Collect MOTB team keys that appear in TC games
        var relevantTeamKeys = new HashSet<Guid>();
        foreach (var tcGame in tcGames)
        {
            if (espnIdToTeam.TryGetValue(tcGame.HomeTeam.EspnId, out var home))
                relevantTeamKeys.Add(home.Key!.Value);
            if (espnIdToTeam.TryGetValue(tcGame.AwayTeam.EspnId, out var away))
                relevantTeamKeys.Add(away.Key!.Value);
        }

        // Load MOTB games by bracket keys (small set — no SQL truncation risk),
        // then filter in-memory for games where both teams are relevant
        var allMotbGames = new List<TGame>();
        if (relevantTeamKeys.Count > 0 && bracketToTournamentName.Count > 0)
        {
            var bracketKeyList = string.Join(",", bracketToTournamentName.Keys.Select(k => $"'{k}'"));
            var results = await TGame.SelectByPredictAsync($"TBracketKey IN ({bracketKeyList})");
            allMotbGames.AddRange(results.Where(g =>
                g.Team1TTeamKey.HasValue && relevantTeamKeys.Contains(g.Team1TTeamKey.Value) &&
                g.Team2TTeamKey.HasValue && relevantTeamKeys.Contains(g.Team2TTeamKey.Value)));
        }

        // Build team pair dictionary from query results
        var motbGamesByTeamPair = new Dictionary<string, List<(TGame Game, string TournamentName)>>();
        foreach (var g in allMotbGames)
        {
            var team1EspnId = g.Team1TTeamKey.HasValue
                ? motbTeams.FirstOrDefault(t => t.Key == g.Team1TTeamKey.Value)?.DataCollectorId
                : null;
            var team2EspnId = g.Team2TTeamKey.HasValue
                ? motbTeams.FirstOrDefault(t => t.Key == g.Team2TTeamKey.Value)?.DataCollectorId
                : null;

            if (!string.IsNullOrEmpty(team1EspnId) && !string.IsNullOrEmpty(team2EspnId))
            {
                var pairKey = MakeTeamPairKey(team1EspnId, team2EspnId);
                if (!motbGamesByTeamPair.TryGetValue(pairKey, out var list))
                {
                    list = [];
                    motbGamesByTeamPair[pairKey] = list;
                }
                var tournamentName = bracketToTournamentName.GetValueOrDefault(g.TBracketKey, "");
                list.Add((g, tournamentName));
            }
        }

        var items = new List<GameSyncItemDTO>();

        foreach (var tcGame in tcGames)
        {
            var homeEspnId = tcGame.HomeTeam.EspnId;
            var awayEspnId = tcGame.AwayTeam.EspnId;
            var pairKey = MakeTeamPairKey(homeEspnId, awayEspnId);

            if (!motbGamesByTeamPair.TryGetValue(pairKey, out var candidates) || candidates.Count == 0)
            {
                // No MOTB match found
                items.Add(new GameSyncItemDTO
                {
                    SourceHomeTeam = tcGame.HomeTeam.Name,
                    SourceAwayTeam = tcGame.AwayTeam.Name,
                    SourceHomeScore = tcGame.HomeScore,
                    SourceAwayScore = tcGame.AwayScore,
                    SourceEspnGameId = tcGame.EspnGameId,
                    SourceDate = tcGame.Date,
                    Status = SyncStatus.New
                });
                continue;
            }

            // Emit one row per matching MOTB game (1 TC game → ALL MOTB games with same team pair)
            foreach (var candidate in candidates)
            {
                var motbGame = candidate.Game;
                var tournamentName = candidate.TournamentName;

                // Get MOTB team names
                var motbTeam1Name = motbTeams.FirstOrDefault(t => t.Key == motbGame.Team1TTeamKey)?.Name ?? "";
                var motbTeam2Name = motbTeams.FirstOrDefault(t => t.Key == motbGame.Team2TTeamKey)?.Name ?? "";
                var motbWinnerName = motbTeams.FirstOrDefault(t => t.Key == motbGame.WinnerTTeamKey)?.Name;

                // Map TC Home/Away scores to MOTB Team1/Team2 order
                var motbTeam1EspnId = motbTeams.FirstOrDefault(t => t.Key == motbGame.Team1TTeamKey)?.DataCollectorId;
                var (mappedTeam1Score, mappedTeam2Score, mappedWinnerKey) = MapScores(
                    tcGame, motbTeam1EspnId, motbGame.Team1TTeamKey, motbGame.Team2TTeamKey);

                var needsUpdate =
                    motbGame.Team1Score != mappedTeam1Score ||
                    motbGame.Team2Score != mappedTeam2Score ||
                    motbGame.WinnerTTeamKey != mappedWinnerKey ||
                    motbGame.DataCollectorId != tcGame.EspnGameId;

                items.Add(new GameSyncItemDTO
                {
                    TournamentName = tournamentName,
                    SourceHomeTeam = tcGame.HomeTeam.Name,
                    SourceAwayTeam = tcGame.AwayTeam.Name,
                    SourceHomeScore = tcGame.HomeScore,
                    SourceAwayScore = tcGame.AwayScore,
                    SourceEspnGameId = tcGame.EspnGameId,
                    SourceDate = tcGame.Date,
                    MotbRoundNumber = motbGame.RoundNumber,
                    MotbGameNumber = motbGame.GameNumber,
                    MotbTeam1 = motbTeam1Name,
                    MotbTeam2 = motbTeam2Name,
                    MotbTeam1Score = motbGame.Team1Score,
                    MotbTeam2Score = motbGame.Team2Score,
                    MotbWinner = motbWinnerName,
                    MotbGameKey = motbGame.Key,
                    Status = needsUpdate ? SyncStatus.Updated : SyncStatus.Unchanged
                });
            }
        }

        return new DataSyncPreviewDTO<GameSyncItemDTO>
        {
            NewCount = items.Count(i => i.Status == SyncStatus.New),
            UpdatedCount = items.Count(i => i.Status == SyncStatus.Updated),
            UnchangedCount = items.Count(i => i.Status == SyncStatus.Unchanged),
            Items = items
        };
    }

    public async Task<SyncResultDTO> ExecuteGameSyncAsync(string season)
    {
        // TC stores the ending year (e.g. "2026") not "2025-26"
        var tcSeason = ParseTcSeason(season);
        var tcGames = await tcDb.Games
            .Include(g => g.HomeTeam)
            .Include(g => g.AwayTeam)
            .Where(g => g.CompetitionTypeId == "6" && g.Season == tcSeason)
            .ToListAsync();

        var motbTournaments = await TTournament.SelectAllAsync();
        var motbTeams = await TTeam.SelectAllAsync();
        var seasonYear = ParseSeasonYear(season);

        // Build ESPN ID → MOTB team lookup
        var espnIdToTeam = new Dictionary<string, TTeam>();
        foreach (var t in motbTeams)
        {
            if (!string.IsNullOrEmpty(t.DataCollectorId))
                espnIdToTeam.TryAdd(t.DataCollectorId, t);
        }

        // Get bracket keys from season tournaments
        var seasonTournaments = motbTournaments.Where(t => t.Year == seasonYear).ToList();
        var masterBracketKeys = seasonTournaments.Select(t => t.MasterTBracketKey).Distinct().ToList();

        // Collect MOTB team keys that appear in TC games
        var relevantTeamKeys = new HashSet<Guid>();
        foreach (var tcGame in tcGames)
        {
            if (espnIdToTeam.TryGetValue(tcGame.HomeTeam.EspnId, out var home))
                relevantTeamKeys.Add(home.Key!.Value);
            if (espnIdToTeam.TryGetValue(tcGame.AwayTeam.EspnId, out var away))
                relevantTeamKeys.Add(away.Key!.Value);
        }

        // Load MOTB games by bracket keys, then filter in-memory for relevant teams
        var allMotbGames = new List<TGame>();
        if (relevantTeamKeys.Count > 0 && masterBracketKeys.Count > 0)
        {
            var bracketKeyList = string.Join(",", masterBracketKeys.Select(k => $"'{k}'"));
            var results = await TGame.SelectByPredictAsync($"TBracketKey IN ({bracketKeyList})");
            allMotbGames.AddRange(results.Where(g =>
                g.Team1TTeamKey.HasValue && relevantTeamKeys.Contains(g.Team1TTeamKey.Value) &&
                g.Team2TTeamKey.HasValue && relevantTeamKeys.Contains(g.Team2TTeamKey.Value)));
        }

        // Build team pair dictionary from query results
        var motbGamesByTeamPair = new Dictionary<string, List<TGame>>();
        foreach (var g in allMotbGames)
        {
            var team1EspnId = g.Team1TTeamKey.HasValue
                ? motbTeams.FirstOrDefault(t => t.Key == g.Team1TTeamKey.Value)?.DataCollectorId
                : null;
            var team2EspnId = g.Team2TTeamKey.HasValue
                ? motbTeams.FirstOrDefault(t => t.Key == g.Team2TTeamKey.Value)?.DataCollectorId
                : null;

            if (!string.IsNullOrEmpty(team1EspnId) && !string.IsNullOrEmpty(team2EspnId))
            {
                var pairKey = MakeTeamPairKey(team1EspnId, team2EspnId);
                if (!motbGamesByTeamPair.TryGetValue(pairKey, out var list))
                {
                    list = [];
                    motbGamesByTeamPair[pairKey] = list;
                }
                list.Add(g);
            }
        }

        int updated = 0, skipped = 0;
        var updatedBracketKeys = new HashSet<Guid>();

        foreach (var tcGame in tcGames)
        {
            var homeEspnId = tcGame.HomeTeam.EspnId;
            var awayEspnId = tcGame.AwayTeam.EspnId;
            var pairKey = MakeTeamPairKey(homeEspnId, awayEspnId);

            if (!motbGamesByTeamPair.TryGetValue(pairKey, out var candidates) || candidates.Count == 0)
            {
                skipped++;
                continue;
            }

            // Update ALL matching MOTB games (1 TC game → ALL MOTB games with same team pair)
            foreach (var motbGame in candidates)
            {
                // Map TC Home/Away scores to MOTB Team1/Team2 order
                var motbTeam1EspnId = motbTeams.FirstOrDefault(t => t.Key == motbGame.Team1TTeamKey)?.DataCollectorId;
                var (mappedTeam1Score, mappedTeam2Score, mappedWinnerKey) = MapScores(
                    tcGame, motbTeam1EspnId, motbGame.Team1TTeamKey, motbGame.Team2TTeamKey);

                var needsUpdate =
                    motbGame.Team1Score != mappedTeam1Score ||
                    motbGame.Team2Score != mappedTeam2Score ||
                    motbGame.WinnerTTeamKey != mappedWinnerKey ||
                    motbGame.DataCollectorId != tcGame.EspnGameId;

                if (needsUpdate)
                {
                    // Reload game via SelectOneAsync to get a proper DB connection for update
                    var freshGame = await TGame.SelectOneAsync(new TGamePrimaryKey(motbGame.Key));
                    freshGame.Team1Score = mappedTeam1Score;
                    freshGame.Team2Score = mappedTeam2Score;
                    freshGame.WinnerTTeamKey = mappedWinnerKey;
                    freshGame.DataCollectorId = tcGame.EspnGameId;
                    freshGame.Source = "TournamentCollector";
                    await freshGame.UpdateAsync();
                    updated++;
                    updatedBracketKeys.Add(motbGame.TBracketKey);
                    // Propagate winner to next-round game
                    if (mappedWinnerKey.HasValue)
                    {
                        var gameKey = motbGame.Key;

                        // Find next-round game where this game feeds Team1
                        // var tGames = await TGame.SelectByFieldAsync("TBracketKey", bracketKey);
                        var team1NextGames = await TGame.SelectByFieldAsync(TGameFields.Team1PreviousTGameKey, gameKey);
                        if (team1NextGames.Count > 1)
                        {
                            throw new InvalidOperationException(
                                $"Game {motbGame.Key} has {team1NextGames.Count} next-round games linked via Team1PreviousTGameKey. Expected at most 1.");
                        }
                        else if (team1NextGames.Count == 1)
                        {
                            var nextGame = team1NextGames[0];
                            if (nextGame.Team1TTeamKey != mappedWinnerKey)
                            {
                                var freshNext = await TGame.SelectOneAsync(new TGamePrimaryKey(nextGame.Key));
                                freshNext.Team1TTeamKey = mappedWinnerKey;
                                freshNext.Source = "TournamentCollector";
                                await freshNext.UpdateAsync();
                            }
                        }

                        // Find next-round game where this game feeds Team2
                        var team2NextGames = await TGame.SelectByFieldAsync(TGameFields.Team2PreviousTGameKey, gameKey);
                        if (team2NextGames.Count > 1)
                        {
                            throw new InvalidOperationException(
                                $"Game {motbGame.Key} has {team2NextGames.Count} next-round games linked via Team2PreviousTGameKey. Expected at most 1.");
                        }
                        else if (team2NextGames.Count == 1)
                        {
                            var nextGame = team2NextGames[0];
                            if (nextGame.Team2TTeamKey != mappedWinnerKey)
                            {
                                var freshNext = await TGame.SelectOneAsync(new TGamePrimaryKey(nextGame.Key));
                                freshNext.Team2TTeamKey = mappedWinnerKey;
                                freshNext.Source = "TournamentCollector";
                                await freshNext.UpdateAsync();
                            }
                        }
                    }
                }
            }
        }

        // Recalculate leaderboard points only for master brackets that had game updates
        if (updatedBracketKeys.Count > 0)
        {
            await RecalculateLeaderboardsAsync(
                updatedBracketKeys,
                key => TBracket.RecalculatePoints(key));
        }

        return new SyncResultDTO
        {
            InsertedCount = 0,
            UpdatedCount = updated,
            Message = $"Games sync complete. Updated: {updated}, Skipped (no MOTB match): {skipped}."
        };
    }

    internal static async Task RecalculateLeaderboardsAsync(
        HashSet<Guid> updatedBracketKeys,
        Func<Guid, Task<int>> recalculateFunc)
    {
        foreach (var bracketKey in updatedBracketKeys)
        {
            var calcResult = await recalculateFunc(bracketKey);
            if (calcResult > 0)
                throw new Exception($"Leaderboard calculation failed for bracket {bracketKey}. Error code {calcResult}");
        }
    }

    #endregion

    #region Standings

    public async Task<DataSyncPreviewDTO<StandingSyncItemDTO>> PreviewStandingSyncAsync(string season)
    {
        var tcStandings = await tcDb.Standings
            .Include(s => s.Team)
            .Include(s => s.Conference)
            .Where(s => s.Season == season)
            .ToListAsync();

        var motbTeams = await TTeam.SelectAllAsync();
        var motbTournaments = await TTournament.SelectAllAsync();
        var motbConferences = await TConference.SelectAllByForeignKeyTSportKeyAsync(BasketballSportKey);

        var seasonYear = ParseSeasonYear(season);

        // Get all TTournamentToTeam records for tournaments in this season
        var seasonTournaments = motbTournaments.Where(t => t.Year == seasonYear).ToList();
        var allTournamentToTeams = new List<TTournamentToTeam>();
        foreach (var tournament in seasonTournaments)
        {
            var t2ts = await TTournamentToTeam.SelectAllByForeignKeyTTournamentKeyAsync(tournament.Key);
            allTournamentToTeams.AddRange(t2ts);
        }

        var items = new List<StandingSyncItemDTO>();

        foreach (var tc in tcStandings)
        {
            var motbTeam = motbTeams.FirstOrDefault(m =>
                string.Equals(m.Name, tc.Team.Name, StringComparison.OrdinalIgnoreCase));

            var overallRecord = $"{tc.OverallWins}-{tc.OverallLosses}";
            var conferenceRecord = $"{tc.ConferenceWins}-{tc.ConferenceLosses}";

            if (motbTeam == null)
            {
                items.Add(new StandingSyncItemDTO
                {
                    SourceTeamName = tc.Team.Name,
                    SourceConference = tc.Conference?.Name ?? "",
                    SourceOverallRecord = overallRecord,
                    SourceConferenceRecord = conferenceRecord,
                    SourceConferenceRank = tc.ConferenceRank,
                    Status = SyncStatus.New // Team not found in MOTB
                });
                continue;
            }

            // Find the TTournamentToTeam record
            var t2t = allTournamentToTeams.FirstOrDefault(x => x.TTeamKey == motbTeam.Key);

            if (t2t == null)
            {
                items.Add(new StandingSyncItemDTO
                {
                    SourceTeamName = tc.Team.Name,
                    SourceConference = tc.Conference?.Name ?? "",
                    SourceOverallRecord = overallRecord,
                    SourceConferenceRecord = conferenceRecord,
                    SourceConferenceRank = tc.ConferenceRank,
                    Status = SyncStatus.New // No TTournamentToTeam record
                });
                continue;
            }

            var needsUpdate =
                !string.Equals(t2t.OverallRecord ?? "", overallRecord, StringComparison.Ordinal) ||
                !string.Equals(t2t.ConferenceRecord ?? "", conferenceRecord, StringComparison.Ordinal) ||
                (tc.ConferenceRank.HasValue && t2t.Seed != tc.ConferenceRank.Value);

            // Resolve conference key
            var motbConference = tc.Conference != null
                ? motbConferences.FirstOrDefault(c =>
                    string.Equals(c.Name, tc.Conference.Name, StringComparison.OrdinalIgnoreCase))
                : null;

            if (motbConference != null && t2t.TConferenceKey != motbConference.Key)
                needsUpdate = true;

            items.Add(new StandingSyncItemDTO
            {
                SourceTeamName = tc.Team.Name,
                SourceConference = tc.Conference?.Name ?? "",
                SourceOverallRecord = overallRecord,
                SourceConferenceRecord = conferenceRecord,
                SourceConferenceRank = tc.ConferenceRank,
                MotbTournamentToTeamKey = t2t.Key,
                MotbOverallRecord = t2t.OverallRecord ?? "",
                MotbConferenceRecord = t2t.ConferenceRecord ?? "",
                MotbSeed = t2t.Seed,
                Status = needsUpdate ? SyncStatus.Updated : SyncStatus.Unchanged
            });
        }

        return new DataSyncPreviewDTO<StandingSyncItemDTO>
        {
            NewCount = items.Count(i => i.Status == SyncStatus.New),
            UpdatedCount = items.Count(i => i.Status == SyncStatus.Updated),
            UnchangedCount = items.Count(i => i.Status == SyncStatus.Unchanged),
            Items = items
        };
    }

    public async Task<SyncResultDTO> ExecuteStandingSyncAsync(string season)
    {
        var tcStandings = await tcDb.Standings
            .Include(s => s.Team)
            .Include(s => s.Conference)
            .Where(s => s.Season == season)
            .ToListAsync();

        var motbTeams = await TTeam.SelectAllAsync();
        var motbTournaments = await TTournament.SelectAllAsync();
        var motbConferences = await TConference.SelectAllByForeignKeyTSportKeyAsync(BasketballSportKey);

        var seasonYear = ParseSeasonYear(season);

        var seasonTournaments = motbTournaments.Where(t => t.Year == seasonYear).ToList();
        var allTournamentToTeams = new List<TTournamentToTeam>();
        foreach (var tournament in seasonTournaments)
        {
            var t2ts = await TTournamentToTeam.SelectAllByForeignKeyTTournamentKeyAsync(tournament.Key);
            allTournamentToTeams.AddRange(t2ts);
        }

        int updated = 0, skipped = 0;

        foreach (var tc in tcStandings)
        {
            var motbTeam = motbTeams.FirstOrDefault(m =>
                string.Equals(m.Name, tc.Team.Name, StringComparison.OrdinalIgnoreCase));

            if (motbTeam == null) { skipped++; continue; }

            var t2t = allTournamentToTeams.FirstOrDefault(x => x.TTeamKey == motbTeam.Key);
            if (t2t == null) { skipped++; continue; }

            var overallRecord = $"{tc.OverallWins}-{tc.OverallLosses}";
            var conferenceRecord = $"{tc.ConferenceWins}-{tc.ConferenceLosses}";

            var motbConference = tc.Conference != null
                ? motbConferences.FirstOrDefault(c =>
                    string.Equals(c.Name, tc.Conference.Name, StringComparison.OrdinalIgnoreCase))
                : null;

            var needsUpdate =
                !string.Equals(t2t.OverallRecord ?? "", overallRecord, StringComparison.Ordinal) ||
                !string.Equals(t2t.ConferenceRecord ?? "", conferenceRecord, StringComparison.Ordinal) ||
                (tc.ConferenceRank.HasValue && t2t.Seed != tc.ConferenceRank.Value) ||
                (motbConference != null && t2t.TConferenceKey != motbConference.Key);

            if (needsUpdate)
            {
                t2t.OverallRecord = overallRecord;
                t2t.ConferenceRecord = conferenceRecord;
                if (tc.ConferenceRank.HasValue)
                    t2t.Seed = tc.ConferenceRank.Value;
                if (motbConference != null)
                    t2t.TConferenceKey = motbConference.Key;
                t2t.Conference = tc.Conference?.Name ?? t2t.Conference;
                t2t.Source = "TournamentCollector";
                await t2t.UpdateAsync();
                updated++;
            }
        }

        return new SyncResultDTO
        {
            InsertedCount = 0,
            UpdatedCount = updated,
            Message = $"Standings sync complete. Updated: {updated}, Skipped: {skipped}."
        };
    }

    #endregion

    #region Helpers

    private static string MakeTeamPairKey(string espnId1, string espnId2)
    {
        return string.CompareOrdinal(espnId1, espnId2) <= 0
            ? $"{espnId1}|{espnId2}"
            : $"{espnId2}|{espnId1}";
    }

    private static (int? Team1Score, int? Team2Score, Guid? WinnerKey) MapScores(
        Entities.TcGame tcGame, string? motbTeam1EspnId,
        Guid? motbTeam1Key, Guid? motbTeam2Key)
    {
        if (tcGame.HomeScore == null && tcGame.AwayScore == null)
            return (null, null, null);

        // Determine if MOTB Team1 is the home or away team
        bool team1IsHome = motbTeam1EspnId == tcGame.HomeTeam.EspnId;

        var team1Score = team1IsHome ? tcGame.HomeScore : tcGame.AwayScore;
        var team2Score = team1IsHome ? tcGame.AwayScore : tcGame.HomeScore;

        Guid? winnerKey = null;
        if (team1Score.HasValue && team2Score.HasValue)
        {
            if (team1Score.Value > team2Score.Value)
                winnerKey = motbTeam1Key;
            else if (team2Score.Value > team1Score.Value)
                winnerKey = motbTeam2Key;
        }

        return (team1Score, team2Score, winnerKey);
    }

    private static int ParseSeasonYear(string season)
    {
        // Season format could be "2025-26" or "2026"
        // TTournament.Year stores the ending year (2026), so extract that
        if (season.Contains('-'))
        {
            var startYear = int.Parse(season.Split('-')[0]);
            return startYear + 1;
        }
        return int.Parse(season);
    }

    /// <summary>
    /// Converts MOTB season format to TC season format.
    /// MOTB sends "2025-26", TC stores "2026" (the ending year).
    /// Plain "2026" passes through unchanged.
    /// </summary>
    private static string ParseTcSeason(string season)
    {
        if (season.Contains('-'))
        {
            var startYear = int.Parse(season.Split('-')[0]);
            return (startYear + 1).ToString();
        }
        return season;
    }

    #endregion
}
