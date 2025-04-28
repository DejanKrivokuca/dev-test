using Ignyte.AddressDataTree;
using Ignyte.MOTB.RazorComponents.TournamentBracket.TournamentHierarchyCells;
using Ignyte.TournamentBracket.Blazor;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using System.Net;
using System;
using Ignyte.MOTB.RazorComponents.TournamentBracket.BracketData.InBracket;

namespace Ignyte.MOTB.RazorComponents.TournamentBracket.Boxes
{
    public partial class TeamBox : Ignyte.TournamentBracket.Blazor.View.BoxesBase.TeamBoxBase<TeamCell, BracketTeamData>
    {
        public TeamBoxInputSettings InputSettings { get; set; } = new TeamBoxInputSettings();

        [Parameter]
        public bool IsWinner { get; set; } = false;

        [Parameter, EditorRequired]
        public int? Score { get; set; }

        public string WinnerIcon { get; set; } = "_content/Ignyte.MOTB.RazorComponents/Icons/winner-icon.png";

        public static string IconUrlDefault { get; } = "_content/Ignyte.MOTB.RazorComponents/Icons/shield-crossed-out.png";

        string TeamBoxCssClass = string.Empty;

        protected override async Task OnInitializedAsync()
        {
            if (ExtensionObjects.ContainsKey(TeamBoxExtensionsEnum.InputSettings))
            {
                InputSettings = (ExtensionObjects[TeamBoxExtensionsEnum.InputSettings] as TeamBoxInputSettings)!;
            }
            
            await base.OnInitializedAsync();
        }

        void OnClick(MouseEventArgs e)
        {
            BoxClickArgs args = new BoxClickArgs()
            {
                HierarchyCell = Cell,
                MouseEventArgs = e
            };

            if (ExtensionEventCallbacks.ContainsKey(TeamBoxCallbacksEnum.OnTeamBoxClicked))
            {
                ExtensionEventCallbacks[TeamBoxCallbacksEnum.OnTeamBoxClicked].InvokeAsync(args);
            }

        }

        private void OnScoreInput(ChangeEventArgs e)
        {
            string value = (string)e.Value!;
            int num;

            if (value != string.Empty)
            {
                num = int.Parse((string)e.Value!);
            }
            else
            {
                num = 0;
            }
            
            Score = num;
            Address address = Cell.RequestMyAddress();

            if (ExtensionEventCallbacks.ContainsKey(TeamBoxCallbacksEnum.OnScoreInput))
            {
                ExtensionEventCallbacks[TeamBoxCallbacksEnum.OnScoreInput].InvokeAsync(new ScoreInputArgs(address, num));
            }
        }

        void OnSeedInput(ChangeEventArgs e) 
        {
            (Cell as TeamCell)!.Data!.Seed = int.Parse((string)e.Value!);

            if (ExtensionEventCallbacks.ContainsKey(TeamBoxCallbacksEnum.OnSeedInput))
            {
                ExtensionEventCallbacks[TeamBoxCallbacksEnum.OnSeedInput].InvokeAsync();
            }
        }
    }
}
