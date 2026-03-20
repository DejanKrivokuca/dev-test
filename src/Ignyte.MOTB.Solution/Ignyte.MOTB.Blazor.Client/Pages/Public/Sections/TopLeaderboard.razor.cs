using Ignyte.MOTB.BusinessLayer.Leaderboards;
using Ignyte.MOTB.BusinessLayer.Tournaments;
using Ignyte.MOTB.DataAccess.Leaderboards.Query;
using Ignyte.MOTB.DataAccess.Tournaments.Query;
using Ignyte.MOTB.RazorComponents.SharedClasses;
using Newtonsoft.Json;

namespace Ignyte.MOTB.Blazor.Client.Pages.Public.Sections
{
    public partial class TopLeaderboard : CustomComponentBase
    {
        private const int TopEntriesCount = 5;

        private readonly List<TournamentLeaderboardCard> _tournamentLeaderboards = new();

        protected override async Task OnInitializedAsync()
        {
            try
            {
                await StateManagerInstance.InitializeAsync();

                var tournamentList = await LoadActiveTournaments();

                int delay = 4;
                foreach (var tournament in tournamentList)
                {
                    // Traditional entries
                    var traditionalCard = await FetchLeaderboardCard(
                        tournament.Key!.Value, tournament.Name, Constants.GameTypes.Traditional, Constants.Entry.Name.Traditional, delay);
                    if (traditionalCard != null)
                    {
                        _tournamentLeaderboards.Add(traditionalCard);
                        delay += 2;
                    }

                    // Fantasy entries
                    var fantasyCard = await FetchLeaderboardCard(
                        tournament.Key!.Value, tournament.Name, Constants.GameTypes.Fantasy, Constants.Entry.Name.Fantasy, delay);
                    if (fantasyCard != null)
                    {
                        _tournamentLeaderboards.Add(fantasyCard);
                        delay += 2;
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Failed to load top leaderboard data");
            }
        }

        private async Task<TournamentLeaderboardCard?> FetchLeaderboardCard(
            Guid tournamentKey, string tournamentName, Guid gameTypeKey, string gameTypeLabel, int delay)
        {
            var queryPageObject = new LeaderboardListQueryPageObject
            {
                Take = TopEntriesCount,
                Skip = 0,
                SortBy = "Points",
                SortDirection = Microsoft.AspNetCore.Components.QuickGrid.SortDirection.Descending,
                TournamentKeySearchTerm = tournamentKey,
                GameTypeSearchTerm = gameTypeKey
            };

            string jsonData = JsonConvert.SerializeObject(queryPageObject);
            var leaderboardList = (await leaderboardListPortal.FetchAsync(jsonData, "")).ToList();

            if (leaderboardList.Count == 0) return null;

            var card = new TournamentLeaderboardCard
            {
                TournamentName = tournamentName,
                GameTypeLabel = gameTypeLabel,
                Delay = $".{delay}s",
                Entries = leaderboardList.Select(lb => new LeaderboardEntry
                {
                    EntryName = lb.EntryName,
                    Points = lb.Points,
                    Initial = !string.IsNullOrEmpty(lb.Username) ? lb.Username[..1] : "?",
                    Username = lb.Username,
                    EntryViewUrl = GetEntryViewUrl(lb)
                }).ToList()
            };

            return card;
        }

        private async Task<List<Tournament>> LoadActiveTournaments()
        {
            var queryPageObject = new TournamentListQueryPageObject
            {
                IsActiveSearchTerm = true,
                IsPublishedSearchTerm = true
            };

            string jsonData = JsonConvert.SerializeObject(queryPageObject);
            return (await tournamentListPortal.FetchAsync(jsonData, "")).ToList();
        }

        private static string GetEntryViewUrl(Leaderboard leaderboard)
        {
            var entryKey = leaderboard.TraditionalEntryKey
                           ?? leaderboard.FantasyEntryKey;

            return entryKey.HasValue
                ? $"/entryview/{entryKey.Value}"
                : $"/tournamentbracket/view/{leaderboard.TournamentKey}";
        }
    }

    public class TournamentLeaderboardCard
    {
        public required string TournamentName { get; set; }
        public required string GameTypeLabel { get; set; }
        public required string Delay { get; set; }
        public required List<LeaderboardEntry> Entries { get; set; }
    }

    public class LeaderboardEntry
    {
        public required string EntryName { get; set; }
        public int Points { get; set; }
        public required string Initial { get; set; }
        public required string Username { get; set; }
        public required string EntryViewUrl { get; set; }
    }
}
