using Ignyte.MOTB.RazorComponents.SharedClasses;
using Microsoft.AspNetCore.Components;
using Ignyte.MOTB.RazorComponents.TournamentBracket.BracketData.BracketDto;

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

        private string TeamWinnerCss
        {
            get
            {
                if (WinnerSelected is false) return "game-loser";
                if (IsWinner is false) return "game-loser";
                return IsInFinalGame is false ? "game-winner" : "game-winner final-game-winner";
            }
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
