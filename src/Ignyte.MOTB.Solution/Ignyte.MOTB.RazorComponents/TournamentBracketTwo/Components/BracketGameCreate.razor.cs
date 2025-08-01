using Ignyte.MOTB.RazorComponents.TournamentBracketTwo.EventArguments;
using Ignyte.MOTB.RazorComponents.TournamentBracketTwo.Models;
using Microsoft.AspNetCore.Components;
using Ignyte.MOTB.RazorComponents.TournamentBracket.BracketData.BracketDto;

namespace Ignyte.MOTB.RazorComponents.TournamentBracketTwo.Components
{
    public partial class BracketGameCreate : ComponentBase
    {
        [Parameter] public GameTwo Game { get; set; } = default!;
        [Parameter] public string CssClass { get; set; } = "";
        [Parameter] public bool IsInFinalGame { get; set; }
        [Parameter] public int TopSlotId { get; set; }
        [Parameter] public int BottomSlotId { get; set; }
        [Parameter] public Guid? BracketKey { get; set; }

        // private TeamTwo? Top => Game.Top;
        private Team? Top { get; set; }
        private Team? Bottom { get; set; }

        private int? TopScore => Game.TopScore;
        private int? BottomScore => Game.BottomScore;
        private string _topSlotId = string.Empty;
        private string _bottomSlotId = string.Empty;
        private string WinnerBigLogo => Game.IsBye ? "winner-logo-big" : "";

        protected override void OnInitialized()
        {
            Top = Game.Top;
            Bottom = Game.Bottom;

            _topSlotId = $"slot{TopSlotId.ToString()}";
            _bottomSlotId = $"slot{BottomSlotId.ToString()}";

            // Tell this component to re-render whenever the shared state changes
            StateInstance.OnAllDataChanged += StateInstanceOnAllDataChanged;
            StateInstance.OnDataChanged += StateInstanceOnDataChanged;
            StateInstance.OnAllDataReset += StateInstanceOnAllDataReset;
        }

        /// <summary>
        /// 
        /// </summary>
        private void StateInstanceOnAllDataChanged()
        {
            StateInstance.UpdateBracketObjectGameData(Game.RoundNumber, Game.VirtualGameNumber);
            InvokeAsync(StateHasChanged);
            // safe even when event comes from JS
        }
        
        /// <summary>
        /// 
        /// </summary>
        private void StateInstanceOnAllDataReset()
        {
            Top = null;
            Bottom = null;
            StateInstance.UpdateBracketObjectGameData(Game.RoundNumber, Game.VirtualGameNumber);
            InvokeAsync(StateHasChanged);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void StateInstanceOnDataChanged(object? sender, DataChangedEventArgs e)
        {
            if (e.DestinationVirtualGameNumber == Game.VirtualGameNumber && e.DestinationRoundNumber == Game.RoundNumber)
            {
                if (e.DestinationId == _topSlotId)
                {
                    Top = UpdateTeamData(_topSlotId);
                    UpdateGameData(_topSlotId, false);
                }

                if (e.DestinationId == _bottomSlotId)
                {
                    Bottom = UpdateTeamData(_bottomSlotId);
                    UpdateGameData(_bottomSlotId, false);
                }

                InvokeAsync(StateHasChanged);
                // safe even when event comes from JS
            }

            if (e.SourceVirtualGameNumber == Game.VirtualGameNumber && e.SourceRoundNumber == Game.RoundNumber)
            {
                if (e.SourceId == _topSlotId)
                {
                    Top = null;
                    UpdateGameData(_topSlotId,true);
                }

                if (e.SourceId == _bottomSlotId)
                {
                    Bottom = null;
                    UpdateGameData(_bottomSlotId, true);
                }

                InvokeAsync(StateHasChanged);
                // safe even when event comes from JS
            }

            StateInstance.UpdateBracketObjectGameData(Game.RoundNumber, Game.VirtualGameNumber);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="teamSlotId"></param>
        /// <param name="isNull"></param>
        private void UpdateGameData(string teamSlotId, bool isNull)
        {
            var teamDataBySlot= StateInstance.GetTeamDataBySlot(teamSlotId);
            var teamSlotData = StateInstance.GetTeamSlotData(teamSlotId);

            if (teamDataBySlot is { Count: > 0 } && teamSlotData != null)
            {
                var gameData = StateInstance.GetGameData(teamSlotData.RoundNumber, teamSlotData.VirtualGameNumber);
                if (gameData != null)
                {
                    if (teamSlotData.IsTopTeam)
                    {
                        gameData.Top = isNull ? null : teamDataBySlot[0];
                        gameData.Team1TTeamKey = isNull ? null : teamDataBySlot[0].Key;
                    }
                    else
                    {
                        gameData.Bottom = isNull ? null : teamDataBySlot[0];
                        gameData.Team2TTeamKey = isNull ? null : teamDataBySlot[0].Key;
                    }
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="slotId"></param>
        private Team? UpdateTeamData(string slotId)
        {
            var teamDataBySlot = StateInstance.GetTeamDataBySlot(slotId);
            Team? teamForUpdate = null;

            if (teamDataBySlot is { Count: > 0 })
            {
                teamForUpdate = new Team()
                {
                    Name = teamDataBySlot[0].Name,
                    ShortName = teamDataBySlot[0].ShortName,
                    Icon = teamDataBySlot[0].Icon,
                    Seed = teamDataBySlot[0].Seed,
                    ConferenceRecord = teamDataBySlot[0].ConferenceRecord,
                    OverallRecord = teamDataBySlot[0].OverallRecord
                };
            }

            return teamForUpdate;
        }

        public void Dispose()
        {
            StateInstance.OnAllDataChanged -= StateInstanceOnAllDataChanged;
            StateInstance.OnDataChanged -= StateInstanceOnDataChanged;
            StateInstance.OnAllDataReset -= StateInstanceOnAllDataReset;
        }
    }
}
