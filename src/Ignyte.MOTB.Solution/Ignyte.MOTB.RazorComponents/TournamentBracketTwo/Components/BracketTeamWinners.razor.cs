using Ignyte.MOTB.BusinessLayer.Games;
using Ignyte.MOTB.RazorComponents.SharedClasses;
using Ignyte.MOTB.RazorComponents.TournamentBracket.BracketData.BracketDto;
using Microsoft.AspNetCore.Components;
using System.Runtime.InteropServices;
using Telerik.Windows.Documents.Spreadsheet.Expressions.Functions.LookupAndReference;

namespace Ignyte.MOTB.RazorComponents.TournamentBracketTwo.Components
{
    public partial class BracketTeamWinners : ComponentBase
    {
        //Send the selected winner SlotId to the parent component
        [Parameter] public EventCallback<string> OnWinnerSelected { get; set; }
        [Parameter] public EventCallback OnTeamUpdated { get; set; }

        [Parameter] public bool IsInFinalGame { get; set; }
        [Parameter] public int? Score { get; set; }
        [Parameter] public bool IsWinner { get; set; }
        [Parameter] public Guid? MasterBracketWinnerKey { get; set; }
        [Parameter] public bool WinnerSelected { get; set; }
        [Parameter] public bool ShowBigLogo { get; set; } // BYE / single-team box
        [Parameter] public string TeamSlotId { get; set; } = string.Empty;
        [Parameter] public Team? Team { get; set; }

        [CascadingParameter(Name = "TeamsLogoPathValue")]
        public required string TeamsLogoPath { get; set; }

        [CascadingParameter(Name = "RightToLeftValue")]
        public required bool RightToLeft { get; set; }

        [CascadingParameter(Name = "ShowTeamRecordsValue")]
        public required bool ShowTeamRecords { get; set; }

        protected override async Task OnInitializedAsync()
        {
            Team = StateInstance.GetTeamDataBySlot(TeamSlotId)?.FirstOrDefault(Team);
            await base.OnInitializedAsync();
        }

        public async Task UpdateComponent()
        {
            await OnTeamUpdated.InvokeAsync();
        }

        private string GetTeamCssClass()
        {
            var css = string.Empty;
            if (WinnerSelected)
            {
                if (IsWinner)
                {
                    if (MasterBracketWinnerKey == null || MasterBracketWinnerKey.Value == Guid.Empty)
                    {
                        // Master bracket does not have a winner set, show as final game winner
                        css = "game-winner" + (IsInFinalGame ? " final-game-winner" :  string.Empty);
                    }
                    else if (MasterBracketWinnerKey.Value == Team?.Key)
                    {
                        // Master bracket winner matches this team, show as correct choice
                        css = "game-winner winner-correct-choice";
                    }
                    else
                    {
                        // Master bracket winner does not match this team, show as wrong choice
                        css = "game-winner winner-wrong-choice";
                    }
                }
                else
                {
                    css = "game-loser"; 
                }
            }
            else
            {
                css = "game-loser"; // default 
            }

            return css;
        }

        private string Logo(Team? t)
        {
            if (t == null) return Constants.TeamLogos.Default;
            return string.IsNullOrEmpty(t.Icon) ? Constants.TeamLogos.Default : $"{TeamsLogoPath}{t.Icon}";
        }

        private async Task WinnerSelectedMethod()
        {
            await OnWinnerSelected.InvokeAsync(TeamSlotId);
        }

    }
}
