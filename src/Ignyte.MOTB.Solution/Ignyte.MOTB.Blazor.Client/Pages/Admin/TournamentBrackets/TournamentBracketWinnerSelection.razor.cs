using Ignyte.MOTB.Blazor.Client.Services;
using Telerik.Blazor.Components;

namespace Ignyte.MOTB.Blazor.Client.Pages.Admin.TournamentBrackets
{
    public partial class TournamentBracketWinnerSelection : TournamentBracketPageWithDropdownListBase
    {
        public TelerikNotification? NotificationReference { get; set; }

        string massage { get; set; } = "";

        string[] dropdownListItems =
        [
            "Push team to next round as winner",
            "Remove win of team after this round"
        ];

        void SelectInDropdown(string value)
        {
            if (value == dropdownListItems[0])
            {
                tournamentCell!.SetWinnerOnBracketLine(selectedAddress!);
            }
            else if (value == dropdownListItems[1])
            {
                tournamentCell!.ClearWinnerBracketLine(selectedAddress!);
            }
            else
            {
                throw new NotImplementedException();
            }

            isDropdownOpen = false;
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

        int GetScoreValueByTeamBoxAddress()
        {
            return tournamentCell!.GetRound(selectedAddress![0]).GetGame(selectedAddress![1]).GameData.Score[selectedAddress![2]];
        }

        void SetScoreValueByTeamBoxAddress(int value)
        {
            tournamentCell!.GetRound(selectedAddress![0]).GetGame(selectedAddress![1]).GameData.Score[selectedAddress![2]] = value;
            isDropdownOpen = false;
        }

        private void GoToInitialBracketPosition()
        {
            if (Key == Guid.Empty) return;
            NavigationManagerInstance.NavigateTo($"/administrator/tournamentbracket/teamselection/{Key}");
        }

        private void GoToTournamet()
        {
            if (Key == Guid.Empty) return;
            NavigationManagerInstance.NavigateTo($"/administrator/edittournament/{Key}");
        }

    }
}
