using Ignyte.MOTB.RazorComponents.SharedClasses;
using Ignyte.MOTB.RazorComponents.TournamentBracket.BracketData.BracketDto;
using Ignyte.MOTB.RazorComponents.TournamentBracketTwo.Models;
using Microsoft.AspNetCore.Components;
using System.ComponentModel.Design;

namespace Ignyte.MOTB.RazorComponents.TournamentBracketTwo.Components
{
    public partial class Bracket : CustomComponentBase
    {
        [Parameter] public int BracketSize { get; set; } = 16;
        [Parameter] public string TeamsLogoPath { get; set; } = Constants.TeamLogos.Path;
        [Parameter] public BracketData? CurrentBracketData { get; set; }
        [Parameter] public bool RightToLeft { get; set; }

        [Parameter] public BracketMode Mode { get; set; } = BracketMode.View;

        protected override async Task OnInitializedAsync()
        {
            // Every page _must_ initialize the state manager
            await StateManagerInstance.InitializeAsync();
        }

        string GetCssUpdate(BracketData? bracketData)
        {
            if (bracketData == null)
            {
                return string.Empty;
            }

            var result = bracketData.BracketType switch
            {
                BracketTypeEnum.Teams64 => "tournamentbracket-bracket-scrollable-64",
                BracketTypeEnum.Teams128 => "tournamentbracket-bracket-scrollable-64",
                _ => "tournamentbracket-bracket-scrollable-down-lg"
            };
            return result;
        }

        string GetCssClassForBiggerBrackets(BracketData? bracketData)
        {
            var result = string.Empty;

            if (bracketData == null)
            {
                result = string.Empty;
            }
            else if (Mode == BracketMode.Create)
            {
                result = "bracket-create-mode";
            }
            else
            {
                result = string.Empty;
            }

            return result;
        }
    }
}
