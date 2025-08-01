using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Ignyte.MOTB.RazorComponents.TournamentBracket.BracketData.BracketDto;
using Ignyte.MOTB.RazorComponents.TournamentBracketTwo.Models;
using Ignyte.MOTB.RazorComponents.TournamentBracketTwo.Services;

using Microsoft.AspNetCore.Components;

using System.Runtime.CompilerServices;

namespace Ignyte.MOTB.RazorComponents.TournamentBracketTwo.Components
{
    public partial class BracketDesktopScoresWinners : ComponentBase
    {
        [Parameter] public int BracketSize { get; set; } = 16;
        [Parameter] public bool UseMock { get; set; }
        [Parameter] public BracketData? CurrentBracketData { get; set; }
        [Parameter] public bool RightToLeft { get; set; }

        // A dictionary: RoundNumber → how many games are in all previous rounds
        private readonly Dictionary<int, int> _roundOffsets = new();

        private Dictionary<(int RoundNumber, int VirtualGameNumber), BracketGameScoresWinners> _bracketGameReferences =
            new();

        private bool IsInteractive { get; set; }
        private string _renderMode = "unknown";
        private bool _loaded;
        private bool _refsAssigned;
        
        public List<RoundTwo> Rounds
        {
            get
            {
                if (CurrentBracketData != null)
                {
                    return RightToLeft
                        ? BracketTreeBuilder.BuildFullBracketTree(CurrentBracketData, BracketSize)
                            .OrderByDescending(r => r.RoundNumber).ToList() // finale levo
                        : BracketTreeBuilder.BuildFullBracketTree(CurrentBracketData, BracketSize)
                            .OrderBy(r => r.RoundNumber).ToList();
                }
                else
                {
                    return [];
                }
            }
        }

        protected override Task OnAfterRenderAsync(bool firstRender)
        {
            if (!_refsAssigned && _loaded)
            {
                _refsAssigned = true;

                // @ref values are now populated since at least one render cycle has completed
                StateInstance.SetDesktopGameReferences(_bracketGameReferences);
            }

            return base.OnAfterRenderAsync(firstRender);
        }
        
        protected override async Task OnInitializedAsync()
        {
            await base.OnInitializedAsync();
            await StateManagerInstance.InitializeAsync();

            var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
            _renderMode = localRenderMode.ToString();


            if (localRenderMode is RenderModes.WasmInteractive or RenderModes.ServerInteractive)
            {
                IsInteractive = true;
                if (CurrentBracketData is null)
                {
                    throw new ArgumentNullException(nameof(CurrentBracketData),
                        "CurrentBracketData cannot be null or empty.");
                }
                
                StateInstance.ClearTeamSlotData();
                StateInstance.LoadDataScoresWinners(CurrentBracketData, BracketSize);
                
                // assume Rounds is already populated at this point
                var cumulative = 0;
                foreach (var r in Rounds.OrderBy(r => r.RoundNumber))
                {
                    _roundOffsets[r.RoundNumber] = cumulative;
                    cumulative += r.Games.Count * 2;
                }
                
                _loaded = true;
            }
        }

        private void GameUpdated()
        {
            StateHasChanged();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="chunkPair"></param>
        /// <param name="fullTop"></param>
        /// <param name="fullBottom"></param>
        /// <param name="bracketKey"></param>
        /// <param name="isGameForFirstParentTeam"></param>
        private void FillInData(GameTwo chunkPair, string fullTop, string fullBottom, Guid? bracketKey,
            bool isGameForFirstParentTeam)
        {
            if (chunkPair.Top != null)
            {
                StateInstance.AddTeamDataBySlot(fullTop, [chunkPair.Top]);
            }
            else
            {
                StateInstance.DeleteTeamDataBySlot(fullTop);
            }

            StateInstance.AddTeamSlotData(fullTop, true, bracketKey, chunkPair.RoundNumber, chunkPair.VirtualGameNumber, chunkPair.TopIsWinner);
            StateInstance.AddInverseTeamSlotData(chunkPair.RoundNumber, chunkPair.VirtualGameNumber, fullTop, true);

            if (chunkPair.Bottom != null)
            {
                StateInstance.AddTeamDataBySlot(fullBottom, [chunkPair.Bottom]);
            }
            else
            {
                StateInstance.DeleteTeamDataBySlot(fullBottom);
            }

            StateInstance.AddTeamSlotData(fullBottom, false, bracketKey, chunkPair.RoundNumber, chunkPair.VirtualGameNumber, chunkPair.BottomIsWinner);
            StateInstance.AddInverseTeamSlotData(chunkPair.RoundNumber, chunkPair.VirtualGameNumber, fullBottom, false);
            
            StateInstance.AddGameData(chunkPair.RoundNumber, chunkPair.VirtualGameNumber, chunkPair, isGameForFirstParentTeam);
            
            StateInstance.UpdateBracketObjectGameData(chunkPair.RoundNumber, chunkPair.VirtualGameNumber);
        }
        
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
