using Ignyte.MOTB.RazorComponents.TournamentBracket.PageBases;
using Ignyte.MOTB.RazorComponents.TournamentBracket.Components;

namespace Ignyte.MOTB.Blazor.Client.Pages.Admin.TournamentBrackets
{
    public partial class TournamentBracketWinnerSelection : TournamentBracketPageBase
    {
        TeamBoxInputSettings teamBoxInputSettings { get; set; } = new TeamBoxInputSettings()
        {
            IsScoreChangeble = true,
            IsSeedChangeble = false
        };

        string message { get; set; } = "";

        protected override async Task OnInitializedAsync()
        {
            await base.OnInitializedAsync();

            await CheckAndFillTeamPreviousGameKeysInDB();
        }


        async Task SaveBracket()
        {
            await SaveTournamentInDb();
            // Update master bracket
            var bracketKey = tournamentVM.Model.MasterTBracketKey;
            await bracketViewModel.RefreshAsync(() => bracketPortal.FetchAsync(bracketKey));
            await bracketViewModel.SaveAsync();

            if (bracketViewModel.Exception == null)
            {
                TNS.ShowSuccess("Winners are saved");
            }
            else
            {
                TNS.ShowError("Mastrer bracket calculate points failed");
            }
        }

        private void GoToInitialBracketPosition()
        {
            if (Key == Guid.Empty) return;
            NavigationManagerInstance.NavigateTo($"/administrator/tournamentbracket/teamselection/{Key}");
        }

        private void GoToTournament()
        {
            if (Key == Guid.Empty) return;
            NavigationManagerInstance.NavigateTo($"/administrator/edittournament/{Key}");
        }

    }
}
