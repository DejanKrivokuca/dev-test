using Ignyte.AddressDataTree;
using Ignyte.MOTB.RazorComponents.TournamentBracket.TournamentHierarchyCells;
using Ignyte.TournamentBracket.Blazor;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using System.Net;
using System;
using Ignyte.MOTB.RazorComponents.TournamentBracket.BracketData.InBracket;

namespace Ignyte.MOTB.RazorComponents.TournamentBracket.Components
{
    public partial class TeamBox : Ignyte.TournamentBracket.Blazor.View.AbsolutePosition.BoxesBase.TeamBox<TeamCell, BracketTeamData>
    {
        public TeamBoxInputSettings InputSettings { get; set; } = new TeamBoxInputSettings();

        [Parameter]
        public bool IsWinner { get; set; } = false;

        public string WinnerIcon { get; set; } = "_content/Ignyte.MOTB.RazorComponents/Icons/winner-icon.png";

        public static string IconUrlDefault { get; } = "_content/Ignyte.MOTB.RazorComponents/Icons/shield-crossed-out.png";

        string TeamBoxCssClass = string.Empty;

        protected override async Task OnInitializedAsync()
        {
            if (Extensions.ContainsKey(TeamBoxExtensionsEnum.InputSettings))
            {
                InputSettings = (Extensions[TeamBoxExtensionsEnum.InputSettings] as TeamBoxInputSettings)!;
            }
            
            await base.OnInitializedAsync();
        }

        void OnClick(MouseEventArgs e)
        {
            BoxClickArgs args = new BoxClickArgs()
            {
                HierarchyCell = TeamCell,
                MouseEventArgs = e
            };

            if (EventCallbacks.ContainsKey(TeamBoxCallbacksEnum.OnTeamBoxClicked))
            {
                EventCallbacks[TeamBoxCallbacksEnum.OnTeamBoxClicked].InvokeAsync(args);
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
            Address address = TeamCell.RequestMyAddress();

            if (EventCallbacks.ContainsKey(TeamBoxCallbacksEnum.OnScoreInput))
            {
                EventCallbacks[TeamBoxCallbacksEnum.OnScoreInput].InvokeAsync(new ScoreInputArgs(address, num));
            }
        }

        void OnSeedInput(ChangeEventArgs e) 
        {
            (TeamCell as TeamCell)!.Data!.Seed = int.Parse((string)e.Value!);

            if (EventCallbacks.ContainsKey(TeamBoxCallbacksEnum.OnSeedInput))
            {
                EventCallbacks[TeamBoxCallbacksEnum.OnSeedInput].InvokeAsync();
            }
        }
    }
}
