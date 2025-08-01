using Ignyte.MOTB.RazorComponents.TournamentBracket.BracketData.BracketDto;
using Ignyte.MOTB.RazorComponents.TournamentBracketTwo.Models;
using Ignyte.MOTB.RazorComponents.TournamentBracketTwo.Services;
using Microsoft.AspNetCore.Components;
using Ignyte.MOTB.RazorComponents.SharedClasses;

namespace Ignyte.MOTB.RazorComponents.TournamentBracketTwo.Components
{
    public partial class BracketDesktop : ComponentBase
    {
        [Parameter] public int BracketSize { get; set; } = 16;
        [Parameter] public bool UseMock { get; set; }
        [Parameter] public string TeamsLogoPath { get; set; } = Constants.TeamLogos.Path;
        [Parameter] public BracketData? CurrentBracketData { get; set; }
        [Parameter] public bool RightToLeft { get; set; }
        
        public required IReadOnlyList<RoundTwo> Rounds;

        protected override Task OnInitializedAsync()
        {
            base.OnInitializedAsync();


            if (CurrentBracketData is null)
            {
                throw new ArgumentNullException(nameof(CurrentBracketData), "CurrentBracketData cannot be null or empty.");
            }
            else
            {
                Rounds = BracketTreeBuilder.BuildFullBracketTree(CurrentBracketData, BracketSize);
            }

            return Task.CompletedTask;
        }

        private IEnumerable<RoundTwo> GetRounds()
            => RightToLeft
                ? Rounds.OrderByDescending(r => r.RoundNumber)   // finale levo
                : Rounds.OrderBy(r => r.RoundNumber);            // finale desno

        private string RowSizeClass(RoundTwo r)
        {
            if (r.Name == "Final")
            {
                var valueToReturn = BracketSize switch
                {
                    4 => "bracket-row-4-final",
                    8 => "bracket-row-8-final",
                    12 => "bracket-row-16-final",
                    16 => "bracket-row-16-final",
                    32 => "bracket-row-32-final",
                    64 => "bracket-row-64-final",
                    128 => "bracket-row-128-final",
                    _ => "bracket-row-16-final"
                };

                return valueToReturn;
            }

            return r.RowSize == 1 ? string.Empty : $"bracket-row-size-{r.RowSize}";
        }
    }
}
