using Microsoft.AspNetCore.Components;
using Ignyte.MOTB.RazorComponents.TournamentBracket.BracketData.BracketDto;

namespace Ignyte.MOTB.RazorComponents.TournamentBracketTwo.Components
{
    public partial class BracketTeamCreate : ComponentBase
    {
        [Parameter] public Team? Team { get; set; }
        [Parameter] public bool IsEmpty { get; set; }
        [Parameter] public bool IsInFinalGame { get; set; }
        [Parameter] public int? Score { get; set; }
        [Parameter] public bool IsWinner { get; set; }
        [Parameter] public bool WinnerSelected { get; set; }
        [Parameter] public bool ShowBigLogo { get; set; } // BYE / single-team box
        [Parameter] public Guid? BracketKey { get; set; }
        [Parameter] public bool IsTopTeam { get; set; }
        [Parameter] public string SlotId { get; set; } = string.Empty;
        [Parameter] public int VirtualGameNumber { get; set; }
        [Parameter] public int RoundNumber { get; set; }

        [CascadingParameter(Name = "TeamsLogoPathValue")]
        public required string TeamsLogoPath { get; set; }

        [CascadingParameter(Name = "RightToLeftValue")]
        public required bool RightToLeft { get; set; }

        protected override void OnInitialized()
        {
            // Tell this component to re-render whenever the shared state changes
            if (Team != null)
            {
                StateInstance.AddTeamDataBySlot(SlotId, [Team]);
            }

            StateInstance.AddTeamSlotData(SlotId, IsTopTeam, BracketKey, RoundNumber, VirtualGameNumber, IsWinner);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private string GetCSSForDragDrop()
        {
            return $"bracket-team {(ShowBigLogo ? "logo-big" : "")} {TeamWinnerCss}";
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

        private string ScoreText => (Score is not null ? Score.ToString() : string.Empty) ?? string.Empty;
    }
}
