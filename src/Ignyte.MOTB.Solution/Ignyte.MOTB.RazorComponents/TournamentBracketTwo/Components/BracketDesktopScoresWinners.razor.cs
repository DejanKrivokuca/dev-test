using Ignyte.MOTB.RazorComponents.TournamentBracket.BracketData.BracketDto;
using Ignyte.MOTB.RazorComponents.TournamentBracketTwo.Models;
using Ignyte.MOTB.RazorComponents.TournamentBracketTwo.Services;
using Microsoft.AspNetCore.Components;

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

        private List<RoundTwo> _rounds = new();
        private List<List<BracketRenderNode>> _renderNodesPerRound = new();

        private Dictionary<(int RoundNumber, int VirtualGameNumber), BracketGameScoresWinners> _bracketGameReferences =
            new();

        private bool _loaded;
        private bool _refsAssigned;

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

            StateInstance.OnExternalDataChanged += StateInstance_OnExternalDataChanged;

            if (CurrentBracketData is null)
            {
                throw new ArgumentNullException(nameof(CurrentBracketData),
                    "CurrentBracketData cannot be null or empty.");
            }

            // Prepare rounds list (cached, calculated only once)
            _rounds = (RightToLeft
                    ? BracketTreeBuilder.BuildFullBracketTree(CurrentBracketData, BracketSize)
                        .OrderByDescending(r => r.RoundNumber)
                    : BracketTreeBuilder.BuildFullBracketTree(CurrentBracketData, BracketSize)
                        .OrderBy(r => r.RoundNumber))
                .ToList();

            StateInstance.ClearTeamSlotData();
            StateInstance.LoadDataScoresWinners(CurrentBracketData, BracketSize);

            // assume Rounds is already populated at this point
            var cumulative = 0;
            foreach (var r in _rounds.OrderBy(r => r.RoundNumber))
            {
                _roundOffsets[r.RoundNumber] = cumulative;
                cumulative += r.Games.Count * 2;
            }

            PrepareRenderNodes();

            _loaded = true;
        }
        
        private void StateInstance_OnExternalDataChanged()
        {
            if (CurrentBracketData != null)
            {
                _rounds = (RightToLeft
                    ? BracketTreeBuilder.BuildFullBracketTree(CurrentBracketData, BracketSize)
                        .OrderByDescending(r => r.RoundNumber)
                    : BracketTreeBuilder.BuildFullBracketTree(CurrentBracketData, BracketSize)
                        .OrderBy(r => r.RoundNumber)).ToList();
            }

            StateHasChanged();
        }

        /// <summary>
        /// Prepares the render nodes for each round in the bracket structure.
        /// </summary>
        /// <remarks>This method organizes and populates render nodes for all rounds in the bracket,
        /// including final and non-final rounds. Each render node represents a visual slot for a game in the bracket,
        /// with associated metadata such as team information, scores, and CSS styling. The method ensures that render
        /// nodes are correctly structured and linked to their respective games and slots.</remarks>
        private void PrepareRenderNodes()
        {
            // Fill render nodes in  advance
            _renderNodesPerRound = new List<List<BracketRenderNode>>();
            foreach (var round in _rounds)
            {
                var roundSlots = new List<BracketRenderNode>();
                foreach (var chunk in round.Games.Chunk(2).Select((pair, idx) => new { pair, idx }))
                {
                    var offset = _roundOffsets[round.RoundNumber];
                    var baseIndex = offset + chunk.idx * 4;
                    var fullTop0 = $"slot{baseIndex}";
                    var fullBottom0 = $"slot{baseIndex + 1}";
                    var fullTop1 = $"slot{baseIndex + 2}";
                    var fullBottom1 = $"slot{baseIndex + 3}";

                    var chunkPair0 = chunk.pair[0];

                    if (round.Name == "Final")
                    {
                        roundSlots.Add(new BracketRenderNode
                        {
                            Game = chunkPair0,
                            TopSlot = fullTop0,
                            BottomSlot = fullBottom0,
                            IsGameForParentTopTeam = false,
                            IsFinal = true,
                            RoundNumber = chunkPair0.RoundNumber,
                            VirtualGameNumber = chunkPair0.VirtualGameNumber,
                            CssClass = "bracket-item-v-center",
                            WinnerBigLogo = "",
                            IsBye = chunkPair0.IsBye,
                            Top = chunkPair0.Top,
                            Bottom = chunkPair0.Bottom,
                            TopScore = chunkPair0.TopScore,
                            BottomScore = chunkPair0.BottomScore,
                            TopIsWinner = chunkPair0.TopIsWinner,
                            BottomIsWinner = chunkPair0.BottomIsWinner,
                            WinnerSelected = chunkPair0.WinnerSelected
                        });

                        FillInData(chunkPair0, fullTop0, fullBottom0, CurrentBracketData?.BracketKey, false);
                    }
                    else
                    {
                        var chunkPair1 = chunk.pair[1];

                        roundSlots.Add(new BracketRenderNode
                        {
                            Game = chunkPair0,
                            TopSlot = fullTop0,
                            BottomSlot = fullBottom0,
                            IsGameForParentTopTeam = true,
                            IsFinal = false,
                            RoundNumber = chunkPair0.RoundNumber,
                            VirtualGameNumber = chunkPair0.VirtualGameNumber,
                            CssClass = "bracket-item-top",
                            WinnerBigLogo = "",
                            IsBye = chunkPair0.IsBye,
                            Top = chunkPair0.Top,
                            Bottom = chunkPair0.Bottom,
                            TopScore = chunkPair0.TopScore,
                            BottomScore = chunkPair0.BottomScore,
                            TopIsWinner = chunkPair0.TopIsWinner,
                            BottomIsWinner = chunkPair0.BottomIsWinner,
                            WinnerSelected = chunkPair0.WinnerSelected
                        });

                        FillInData(chunkPair0, fullTop0, fullBottom0, CurrentBracketData?.BracketKey, true);

                        roundSlots.Add(new BracketRenderNode
                        {
                            Game = chunkPair1,
                            TopSlot = fullTop1,
                            BottomSlot = fullBottom1,
                            IsGameForParentTopTeam = false,
                            IsFinal = false,
                            RoundNumber = chunkPair1.RoundNumber,
                            VirtualGameNumber = chunkPair1.VirtualGameNumber,
                            CssClass = "bracket-item-bottom",
                            WinnerBigLogo = "",
                            IsBye = chunkPair1.IsBye,
                            Top = chunkPair1.Top,
                            Bottom = chunkPair1.Bottom,
                            TopScore = chunkPair1.TopScore,
                            BottomScore = chunkPair1.BottomScore,
                            TopIsWinner = chunkPair1.TopIsWinner,
                            BottomIsWinner = chunkPair1.BottomIsWinner,
                            WinnerSelected = chunkPair1.WinnerSelected
                        });

                        FillInData(chunkPair1, fullTop1, fullBottom1, CurrentBracketData?.BracketKey, false);
                    }
                }
                _renderNodesPerRound.Add(roundSlots);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private async Task GameUpdated()
        {
            if (CurrentBracketData != null)
            {
                _rounds = (RightToLeft
                    ? BracketTreeBuilder.BuildFullBracketTree(CurrentBracketData, BracketSize)
                        .OrderByDescending(r => r.RoundNumber)
                    : BracketTreeBuilder.BuildFullBracketTree(CurrentBracketData, BracketSize)
                        .OrderBy(r => r.RoundNumber)).ToList();
            }
            await InvokeAsync(StateHasChanged);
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
