using Ignyte.MOTB.Blazor.Client.Services;
using Ignyte.MOTB.BusinessLayer.TournamentLeaderboardUsers;
using Ignyte.MOTB.BusinessLayer.Tournaments;
using Ignyte.MOTB.DataAccess.Tournaments.Query;
using Newtonsoft.Json;
using Telerik.Blazor.Components;

namespace Ignyte.MOTB.Blazor.Client.Pages.Public.Sections
{
    public partial class PlayerScores
    {
        readonly int LeaderboardUsersNumber = 5;

        private string _renderMode = "unknown";

        public List<TournamentLeaderboardUser> listTournamentLeadeboardUser = new List<TournamentLeaderboardUser>();
        public List<Tournament> tournamentList = new List<Tournament>();

        private List<TeamScores> PlayerScoresList = new List<TeamScores>();

        public TelerikNotification? NotificationReference { get; set; }

        protected override async Task OnInitializedAsync()
        {
            try
            {
                // Every page _must_ initialize the state manager
                await StateManagerInstance.InitializeAsync();

                var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
                _renderMode = localRenderMode.ToString();

                tournamentList = await LoadActiveTournaments();

                int delay = 4;

                foreach (var tournament in tournamentList)
                {
                    var tournamentLeaderboardUsersAll = (await tournamentLeaderboardUserListPortal.FetchAsync(tournament.Key)).ToList();
                    listTournamentLeadeboardUser = tournamentLeaderboardUsersAll.Take(LeaderboardUsersNumber).ToList();

                    TeamScores teamScores = new TeamScores()
                    {
                        TeamName = tournament.Name,
                        Delay = $".{delay}s",
                        Players = listTournamentLeadeboardUser.Select(a => new Player()
                        {
                            Initial = a.Username.Substring(0, 1),
                            Name = a.Username,
                            Points = a.TotalPoints.ToString()
                        }).ToList()
                    };

                    PlayerScoresList.Add(teamScores);

                    delay += 2;
                }
            }
            catch (Exception ex)
            {
                NotificationReference?.ShowError($"Failed to load tournament scores: {ex.Message}");
                Logger.LogError(ex, "Failed to load tournament scores.");
            }
        }

        private async Task<List<Tournament>> LoadActiveTournaments()
        {
            List<Tournament> result = new List<Tournament>();

            var tournamentListQueryPageObject = new TournamentListQueryPageObject();

            tournamentListQueryPageObject.IsActive = true;

            string jsonData = JsonConvert.SerializeObject(tournamentListQueryPageObject);
            result = (await tournamentListPortal.FetchAsync(jsonData, "")).ToList();

            return result;
        }
    }

    public class TeamScores
    {
        public required string TeamName { get; set; }
        public required string Delay { get; set; }
        public required List<Player> Players { get; set; }
    }

    public class Player
    {
        public required string Initial { get; set; }
        public required string Name { get; set; }
        public required string Points { get; set; }
    }
}


