using Ignyte.MOTB.Blazor.Client.Services;
using Ignyte.MOTB.BusinessLayer.TournamentGameScores;
using Ignyte.MOTB.BusinessLayer.Tournaments;
using Ignyte.MOTB.DataAccess.Tournaments.Query;
using Newtonsoft.Json;
using Telerik.Blazor.Components;


namespace Ignyte.MOTB.Blazor.Client.Pages.Public.Sections
{
    public partial class LatestScores
    {
        readonly int tournamentGameScoreHistoryDays = 7;

        private string _renderMode = "unknown";

        public List<TournamentGameScore> listTournamentGameScore = new List<TournamentGameScore>();
        public List<Tournament> tournamentList = new List<Tournament>();

        private List<SportScores> PlayerScoresList = new List<SportScores>();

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
                    var tournamentGameScoreAll = (await tournamentGameScoreListPortal.FetchAsync(tournament.Key)).ToList();
                    listTournamentGameScore = tournamentGameScoreAll.Where(t => t.DateLastUpdated >= DateTime.Now.AddDays(-tournamentGameScoreHistoryDays)).ToList();

                    SportScores teamScores = new SportScores()
                    {
                        SportName = tournament.Name,
                        Delay = $".{delay}s",
                        FinalText = "Final",
                        Scores = listTournamentGameScore.Select(a => new MatchScore()
                        {
                            Team1 = a.Team1Name,
                            Score1 = a.Team1Score.ToString(),
                            Team2 = a.Team2Name,
                            Score2 = a.Team2Score.ToString()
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

    public class SportScores
    {
        public required string SportName { get; set; }
        public required string Delay { get; set; }
        public required string FinalText { get; set; }
        public required List<MatchScore> Scores { get; set; }
    }

    public class MatchScore
    {
        public required string Team1 { get; set; }
        public required string Score1 { get; set; }
        public required string Team2 { get; set; }
        public required string Score2 { get; set; }
    }
}
