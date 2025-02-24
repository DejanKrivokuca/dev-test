using Ignyte.AddressDataTree;
using Ignyte.MOTB.RazorComponents.TournamentBracket.Components;
using Ignyte.MOTB.RazorComponents.TournamentBracket.TournamentHierarchyCells;
using Ignyte.TournamentBracket.Blazor;
using Microsoft.AspNetCore.Components;

namespace Ignyte.MOTB.RazorComponents.TournamentBracket
{
    public partial class TournamentBracketLeftToRightWinnerEdit : TournamentBracketLeftToRight
    {
        [Parameter]
        public TeamBoxInputSettings TeamBoxInputSettings { get; set; } = new TeamBoxInputSettings()
        {
            IsScoreChangeble = true,
            IsSeedChangeble = true
        };

        protected override async Task OnInitializedAsync()
        {
            Extensions.Add(TeamBoxExtensionsEnum.InputSettings, TeamBoxInputSettings);

            EventsCallbacks.Add(TeamBoxCallbacksEnum.OnTeamBoxClicked, EventCallback.Factory.Create<object?>(this, (object? arg) => OnTeamBoxClicked((BoxClickArgs)arg!)));
            EventsCallbacks.Add(TeamBoxCallbacksEnum.OnScoreInput, EventCallback.Factory.Create<object?>(this, (object? arg) => OnScoreInput((ScoreInputArgs)arg!)));
            EventsCallbacks.Add(TeamBoxCallbacksEnum.OnSeedInput, EventCallback.Factory.Create<object?>(this, (object? arg) => OnSeedInput()));

            await base.OnInitializedAsync();
        }


        void OnTeamBoxClicked(BoxClickArgs args)
        {
            Address address = args.HierarchyCell.RequestMyAddress();

            if (args.HierarchyCell is TeamCell)
            {
                if (TournamentCell!.GetRound(address[0]).GetGame(address[1]).Data!.WinnerIndex != address[2])
                {
                    // Set new winner
                    TournamentCell!.SetWinnerOnBracketLine(address);
                    StateHasChanged();
                }
                else
                {
                    // Remove winner
                    TournamentCell!.ClearWinnerBracketLine(address);
                    StateHasChanged();
                }
                    
            }
        }

        void OnScoreInput(ScoreInputArgs data)
        {
            int teamIndex = data.Address[data.Address.Count - 1];
            HierarchyCell gameCell = TournamentCell!.ChildCells[data.Address[0]].ChildCells[data.Address[1]];
            ((GameCell)gameCell).Data!.Score[teamIndex] = data.Value;
        }

        void OnSeedInput()
        {
            StateHasChanged();
        }
    }
}
