using Ignyte.MOTB.RazorComponents.SharedClasses;
using Microsoft.AspNetCore.Components;
using Ignyte.MOTB.RazorComponents.TournamentBracket.BracketData.BracketDto;

namespace Ignyte.MOTB.RazorComponents.TournamentBracketTwo.Components
{
    public partial class BracketTeamScoresWinners : ComponentBase
    {
        //Send the selected winner SlotId to the parent component
        [Parameter] public EventCallback<string> OnWinnerSelected { get; set; }
        [Parameter] public EventCallback<(int Score, string TeamSlotId)> OnScoreChanged { get; set; }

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

        [CascadingParameter(Name = "ForCustomerValue")]
        public required bool ForCustomer { get; set; }

        [CascadingParameter(Name = "ShowTeamRecordsValue")]
        public required bool ShowTeamRecords { get; set; }

        public void UpdateComponent()
        {
            StateHasChanged();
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

        private int ScoreText
        {
            get => Score ?? 0;
            set
            {
                Score = value;
                _ = ScoreChangedMethod();
            }
        }

        private string Logo(Team t)
        {
            return string.IsNullOrEmpty(t.Icon) ? Constants.TeamLogos.Default : $"{TeamsLogoPath}{t.Icon}";
        }

        private async Task WinnerSelectedMethod()
        {
            await OnWinnerSelected.InvokeAsync(TeamSlotId);
        }

        private async Task ScoreChangedMethod()
        {
            await OnScoreChanged.InvokeAsync((Score??0, TeamSlotId));
        }
    }
}
