using Ignyte.MOTB.RazorComponents.SharedClasses;
using Ignyte.MOTB.RazorComponents.TournamentBracket.BracketData.BracketDto;
using Microsoft.AspNetCore.Components;

namespace Ignyte.MOTB.RazorComponents.TournamentBracketTwo.Components
{
    public partial class BracketTeam : ComponentBase
    {
        [Parameter] public Team? Team { get; set; }
        [Parameter] public bool IsEmpty { get; set; }
        [Parameter] public bool IsInFinalGame { get; set; }
        [Parameter] public int? Score { get; set; }
        [Parameter] public bool IsWinner { get; set; }
        [Parameter] public bool WinnerSelected { get; set; }
        [Parameter] public bool ShowBigLogo { get; set; } // BYE / single-team box

        [CascadingParameter(Name = "TeamsLogoPathValue")]
        public required string TeamsLogoPath { get; set; }

        [CascadingParameter(Name = "RightToLeftValue")]
        public required bool RightToLeft { get; set; }

        [CascadingParameter(Name = "ShowTeamRecordsValue")]
        public required bool ShowTeamRecords { get; set; }
        
        private string TeamWinnerCss
        {
            get
            {
                if (WinnerSelected is false) return string.Empty;

                if (IsWinner is false) return "game-loser";

                if (IsInFinalGame is false) return "game-winner";

                return "game-winner final-game-winner";
            }
        }

        private string ScoreText => (Score is not null ? Score.ToString() : string.Empty) ?? string.Empty;

        private string Logo(Team t)
        {
            return string.IsNullOrEmpty(t.Icon) ? Constants.TeamLogos.Default : $"{TeamsLogoPath}{t.Icon}";
        }
    }
}
