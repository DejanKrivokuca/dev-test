using Ignyte.MOTB.RazorComponents.TournamentBracketTwo.EventArguments;
using Microsoft.AspNetCore.Components;
using Ignyte.MOTB.RazorComponents.SharedClasses;
using Ignyte.MOTB.RazorComponents.TournamentBracket.BracketData.BracketDto;
using Telerik.Blazor.Components;

namespace Ignyte.MOTB.RazorComponents.TournamentBracketTwo.Components
{
    public partial class DragDropListBox : ComponentBase
    {
        [Parameter, EditorRequired] public string TeamSlotId { get; set; } = default!;
        [Parameter] public string Class { get; set; } = "bracket-dd-body";
        [Parameter] public bool UseForTeam { get; set; }
        [Parameter] public string ScoreText { get; set; } = string.Empty;
        [Parameter] public string TeamWinnerCss { get; set; } = string.Empty;
        [Parameter] public bool ShowBigLogo { get; set; } // BYE / single-team box


        [CascadingParameter(Name = "TeamsLogoPathValue")]
        public required string TeamsLogoPath { get; set; }

        private TelerikListBox<Team> _listBox = default!;

        private List<Team> Items => StateInstance.GetTeamDataBySlot(TeamSlotId);

        protected override void OnInitialized()
        {
            StateInstance.OnAllDataChanged += Rebind;
            StateInstance.OnDataChanged += StateInstanceOnOnDataChanged;
            StateInstance.OnAllDataReset += Rebind;
        }

        private void StateInstanceOnOnDataChanged(object? sender, DataChangedEventArgs e)
        {
            Rebind();
        }

        private void HandleDropEvent(ListBoxDropEventArgs<Team> args)
        {
            if (TeamSlotId == "teamListSelect")
            {
                StateInstance.HandleDropList(args, TeamSlotId);
            }
            else
            {
                var teamSlotData = StateInstance.GetTeamSlotData(TeamSlotId);
                if (args.DestinationListBoxId != "teamListSelect")
                {
                    var destinationData = StateInstance.GetTeamSlotData(args.DestinationListBoxId);

                    if (destinationData != null && teamSlotData != null)
                    {
                        StateInstance.HandleDropTeam(args, destinationData.RoundNumber, destinationData.VirtualGameNumber, TeamSlotId, teamSlotData.RoundNumber, teamSlotData.VirtualGameNumber);
                    }
                }
                else
                {
                    if (teamSlotData != null)
                    {
                        StateInstance.HandleDropTeam(args, -1, -1, TeamSlotId, teamSlotData.RoundNumber, teamSlotData.VirtualGameNumber);
                    }
                }
            }
        }

        private void Rebind()
        {
            InvokeAsync(() =>
            {
                var teamSlotData = StateInstance.GetTeamSlotData(TeamSlotId);
                if (teamSlotData != null)
                {
                    StateInstance.UpdateBracketObjectGameData(teamSlotData.RoundNumber, teamSlotData.VirtualGameNumber);
                }
                
                _listBox?.Rebind();
                StateHasChanged();
            });
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="logo"></param>
        /// <returns></returns>
        private string Logo(string logo)
        {
            return string.IsNullOrEmpty(logo) ? Constants.TeamLogos.Default : $"{TeamsLogoPath}{logo}";
        }

        public void Dispose()
        {
            StateInstance.OnAllDataChanged -= Rebind;
            StateInstance.OnDataChanged -= StateInstanceOnOnDataChanged;
            StateInstance.OnAllDataReset -= Rebind;
        }
    }
}
