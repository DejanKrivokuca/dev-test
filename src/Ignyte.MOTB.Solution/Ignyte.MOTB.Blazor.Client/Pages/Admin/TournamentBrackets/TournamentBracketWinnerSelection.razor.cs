namespace Ignyte.MOTB.Blazor.Client.Pages.Admin.TournamentBrackets
{
    public partial class TournamentBracketWinnerSelection : TournamentBracketPageWithDropdownListBase
    {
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

        async Task SaveResult()
        {
            await SaveTournamentInDb();
            massage = "Winners saved";
        }

    }
}
