using Ignyte.MOTB.RazorComponents.TournamentBracket.PageBases;
using Ignyte.MOTB.Blazor.Client.Services;
using Telerik.Blazor.Components;
using Ignyte.MOTB.RazorComponents.TournamentBracket;
using Microsoft.AspNetCore.Components;
using Ignyte.TournamentBracket.Blazor;
using Ignyte.AddressDataTree;
using Ignyte.MOTB.RazorComponents.TournamentBracket.TournamentHierarchyCells;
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

        public TelerikNotification? NotificationReference { get; set; }

        string massage { get; set; } = "";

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
                NotificationReference.ShowSuccess("Winners are saved");
            }
            else
            {
                NotificationReference?.ShowError("Mastrer bracket calculate points failed");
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
