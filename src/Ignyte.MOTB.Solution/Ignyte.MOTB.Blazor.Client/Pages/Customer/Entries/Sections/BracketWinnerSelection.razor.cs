using Ignyte.MOTB.BusinessLayer.Games;
using Microsoft.AspNetCore.Components;
using Ignyte.MOTB.RazorComponents.TournamentBracket.TournamentHierarchyCells;
using Ignyte.MOTB.BusinessLayer.BracketSizes;
using Ignyte.TournamentBracket.Blazor;
using Ignyte.MOTB.RazorComponents.TournamentBracket;
using Ignyte.MOTB.Blazor.Client.Pages.Customer.Entries.Sections.Brackets;
using Ignyte.MOTB.RazorComponents.TournamentBracket.Components;

namespace Ignyte.MOTB.Blazor.Client.Pages.Customer.Entries.Sections
{
    public partial class BracketWinnerSelection : BracketWinnerPageWithDropdownListBase
    {

        private string _renderMode = "unknown";

        TeamBoxInputSettings teamBoxInputSettings { get; set; } = new TeamBoxInputSettings()
        {
            IsScoreChangeble = false,
            IsSeedChangeble = false
        };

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

        public List<Game> GetBracketGames()
        {
            var games = GetAllGames();
            return games;
        }

        int? GetScoreValueByTeamBoxAddress()
        {
            return tournamentCell!.GetRound(selectedAddress![0]).GetGame(selectedAddress![1]).Data!.Score[selectedAddress![2]];
        }

        void SetScoreValueByTeamBoxAddress(int value)
        {
            tournamentCell!.GetRound(selectedAddress![0]).GetGame(selectedAddress![1]).Data!.Score[selectedAddress![2]] = value;
            isDropdownOpen = false;
        }

        protected override void OnAfterRender(bool firstRender)
        {
            base.OnAfterRender(firstRender);
        }

        protected override Task OnAfterRenderAsync(bool firstRender)
        {
            return base.OnAfterRenderAsync(firstRender);
        }

        internal async Task ReloadGames(List<Game> newGames)
        {
            Games = newGames;
            await GamesInitialSetup();
            StateHasChanged();
        }
    }
}
