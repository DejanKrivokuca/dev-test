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
        private List<SportScores> sportScoresList = new List<SportScores>();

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
                        FinalText = Localizer["Public_Label_Final"],
                        Scores = listTournamentGameScore.Select(a => new MatchScore()
                        {
                            Team1 = a.Team1Name,
                            Score1 = a.Team1Score,
                            Team2 = a.Team2Name,
                            Score2 = a.Team2Score
                        }).ToList()
                    };

                    sportScoresList.Add(teamScores);

                    delay += 2;
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, Localizer["Error_FailedToLoadTournamentScores"]);
                TNS.ShowError($"Failed to load tournament scores: {ex.Message}");
            }
        }

        private async Task<List<Tournament>> LoadActiveTournaments()
        {
            List<Tournament> result = new List<Tournament>();

            var tournamentListQueryPageObject = new TournamentListQueryPageObject();

            tournamentListQueryPageObject.IsActiveSearchTerm = true;

            string jsonData = JsonConvert.SerializeObject(tournamentListQueryPageObject);
            result = (await tournamentListPortal.FetchAsync(jsonData, "")).ToList();

            return result;
        }

        private string getScoreCssClass(MatchScore matchScore, int score)
        {
            string result;
            
            if (((matchScore.Score1 > matchScore.Score2) && (matchScore.Score1 == score)) ||
                ((matchScore.Score1 < matchScore.Score2) && (matchScore.Score2 == score))
                )
            {
                result = "top-score-number";
            }
            else
            {
                result = "low-score-number";
            }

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
        public required int Score1 { get; set; }
        public required string Team2 { get; set; }
        public required int Score2 { get; set; }
    }
}
