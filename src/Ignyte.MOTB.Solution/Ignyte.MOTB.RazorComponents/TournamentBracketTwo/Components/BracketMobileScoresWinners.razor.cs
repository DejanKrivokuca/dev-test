using Ignyte.MOTB.RazorComponents.TournamentBracket.BracketData.BracketDto;
using Ignyte.MOTB.RazorComponents.TournamentBracketTwo.Models;
using Ignyte.MOTB.RazorComponents.TournamentBracketTwo.Services;
using Microsoft.AspNetCore.Components;
using Ignyte.MOTB.RazorComponents.SharedClasses;

namespace Ignyte.MOTB.RazorComponents.TournamentBracketTwo.Components;

public partial class BracketMobileScoresWinners : ComponentBase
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

    private int _current = 0;
    private string _classForRound = "tb-16-first-round";

    private bool _loaded;
    private bool _refsAssigned;

    protected override Task OnAfterRenderAsync(bool firstRender)
    {
        if (!_refsAssigned && _loaded)
        {
            _refsAssigned = true;

            // @ref values are now populated since at least one render cycle has completed
            StateInstance.SetMobileGameReferences(_bracketGameReferences);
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

        StateInstance.LoadDataScoresWinners(CurrentBracketData, BracketSize);
        StateInstance.ClearTeamSlotData();

        // assume Rounds is already populated at this point
        var cumulative = 0;
        foreach (var r in _rounds.OrderBy(r => r.RoundNumber))
        {
            _roundOffsets[r.RoundNumber] = cumulative;
            cumulative += r.Games.Count * 2;
        }
        
        PrepareRenderNodes();

        _loaded = true;
        SetPageParameters(1);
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



    /// <summary>
    /// 
    /// </summary>
    /// <param name="full"></param>
    /// <returns></returns>
    private static string Short(string full)
    {
        return full switch
        {
            Constants.RoundNames.RoundOf1024 => "R512",
            Constants.RoundNames.RoundOf512 => "R512",
            Constants.RoundNames.RoundOf256 => "R256",
            Constants.RoundNames.RoundOf128 => "R128",
            Constants.RoundNames.RoundOf64 => "R64",
            Constants.RoundNames.RoundOf32 => "R32",
            Constants.RoundNames.RoundOf16 => "R16",
            Constants.RoundNames.QuarterFinals => "QF",
            Constants.RoundNames.SemiFinals => "SF",
            Constants.RoundNames.Final => "F",
            _ => full
        };
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="r"></param>
    /// <returns></returns>
    private string RowSizeClass(RoundTwo r)
    {
        if (r.Name == "Final")
        {
            var valueToReturn = BracketSize switch
            {
                4 => "bracket-row-final",
                8 => "bracket-row-final",
                12 => "bracket-row-final",
                16 => "bracket-row-final",
                32 => "bracket-row-final",
                64 => "bracket-row-final",
                128 => "bracket-row-final",
                _ => "bracket-row-final"
            };

            return valueToReturn;
        }
        else
        {
            return r.RowSize == 1 ? string.Empty : $"bracket-row-size-{r.RowSize}";
        }
    }

    /// <summary>
    /// delta is +1 or -1
    /// </summary>
    /// <param name="delta"></param>
    private void ChangeRound(int delta)
    {
        var newIndex = _current + delta;
        if (newIndex >= 0 && newIndex < _rounds.Count)
            // rounds are 1-based in SetPageParameters
        {
            SetPageParameters(newIndex + 1);
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="pair"></param>
    /// <returns></returns>
    private string ShouldHide(GameTwo[] pair)
    {
        var numberOfRounds = (int)Math.Ceiling(Math.Log2(BracketSize));
        var numberOfGamesInRound = (int)Math.Pow(2, numberOfRounds - pair[0].RoundNumber);
        var roundBracketGames = numberOfGamesInRound / 2;

        if (roundBracketGames > 1)
        {
            switch (roundBracketGames)
            {
                case > 16 and <= 32:
                {
                    if (pair[0].GameNumber > numberOfGamesInRound / 2 && pair[1].GameNumber <= numberOfGamesInRound)
                    {
                        return $"hide-from-{GetOrderLevelName(numberOfRounds - 5)}";
                    }

                    if (pair[0].GameNumber > numberOfGamesInRound / 4 && pair[1].GameNumber <= numberOfGamesInRound / 2)
                    {
                        return $"hide-from-{GetOrderLevelName(numberOfRounds - 4)}";
                    }

                    if (pair[0].GameNumber > numberOfGamesInRound / 8 && pair[1].GameNumber <= numberOfGamesInRound / 4)
                    {
                        return $"hide-from-{GetOrderLevelName(numberOfRounds - 3)}";
                    }

                    if (pair[0].GameNumber > numberOfGamesInRound / 16 &&
                        pair[1].GameNumber <= numberOfGamesInRound / 8)
                    {
                        return $"hide-from-{GetOrderLevelName(numberOfRounds - 2)}";
                    }

                    if (pair[0].GameNumber > numberOfGamesInRound / 32 &&
                        pair[1].GameNumber <= numberOfGamesInRound / 16)
                    {
                        return $"hide-from-{GetOrderLevelName(numberOfRounds - 1)}";
                    }

                    break;
                }
                case > 8 and <= 16:
                {
                    if (pair[0].GameNumber > numberOfGamesInRound / 2 && pair[1].GameNumber <= numberOfGamesInRound)
                    {
                        return $"hide-from-{GetOrderLevelName(numberOfRounds - 4)}";
                    }

                    if (pair[0].GameNumber > numberOfGamesInRound / 4 && pair[1].GameNumber <= numberOfGamesInRound / 2)
                    {
                        return $"hide-from-{GetOrderLevelName(numberOfRounds - 3)}";
                    }

                    if (pair[0].GameNumber > numberOfGamesInRound / 8 && pair[1].GameNumber <= numberOfGamesInRound / 4)
                    {
                        return $"hide-from-{GetOrderLevelName(numberOfRounds - 2)}";
                    }

                    if (pair[0].GameNumber > numberOfGamesInRound / 16 &&
                        pair[1].GameNumber <= numberOfGamesInRound / 8)
                    {
                        return $"hide-from-{GetOrderLevelName(numberOfRounds - 1)}";
                    }

                    break;
                }
                case > 4 and <= 8:
                {
                    if (pair[0].GameNumber > numberOfGamesInRound / 2 && pair[1].GameNumber <= numberOfGamesInRound)
                    {
                        return $"hide-from-{GetOrderLevelName(numberOfRounds - 3)}";
                    }

                    if (pair[0].GameNumber > numberOfGamesInRound / 4 && pair[1].GameNumber <= numberOfGamesInRound / 2)
                    {
                        return $"hide-from-{GetOrderLevelName(numberOfRounds - 2)}";
                    }

                    if (pair[0].GameNumber > numberOfGamesInRound / 8 && pair[1].GameNumber <= numberOfGamesInRound / 4)
                    {
                        return $"hide-from-{GetOrderLevelName(numberOfRounds - 1)}";
                    }

                    break;
                }
                case > 2 and <= 4:
                {
                    if (pair[0].GameNumber > numberOfGamesInRound / 2 && pair[1].GameNumber <= numberOfGamesInRound)
                    {
                        return $"hide-from-{GetOrderLevelName(numberOfRounds - 2)}";
                    }

                    if (pair[0].GameNumber > numberOfGamesInRound / 4 && pair[1].GameNumber <= numberOfGamesInRound / 2)
                    {
                        return $"hide-from-{GetOrderLevelName(numberOfRounds - 1)}";
                    }

                    break;
                }
                case > 1 and <= 2:
                {
                    if (pair[0].GameNumber > numberOfGamesInRound / 2 && pair[1].GameNumber <= numberOfGamesInRound)
                    {
                        return $"hide-from-{GetOrderLevelName(numberOfRounds - 1)}";
                    }

                    break;
                }
            }
        }

        return string.Empty;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="numberToParse"></param>
    /// <returns></returns>
    private string GetOrderLevelName(int numberToParse)
    {
        if (BracketSize == 4)
        {
            return numberToParse switch
            {
                1 => "first-round",
                _ => "first-round"
            };
        }

        if (BracketSize == 8)
        {
            return numberToParse switch
            {
                1 => "first-round",
                2 => "second-round",
                _ => "first-round"
            };
        }

        if (BracketSize == 12)
        {
            return numberToParse switch
            {
                1 => "first-round",
                2 => "second-round",
                3 => "third-round",
                _ => "first-round"
            };
        }

        if (BracketSize == 16)
        {
            return numberToParse switch
            {
                1 => "first-round",
                2 => "second-round",
                3 => "third-round",
                _ => "first-round"
            };
        }

        if (BracketSize == 32)
        {
            return numberToParse switch
            {
                1 => "first-round",
                2 => "second-round",
                3 => "third-round",
                4 => "fourth-round",
                _ => "first-round"
            };
        }

        if (BracketSize == 64)
        {
            return numberToParse switch
            {
                1 => "first-round",
                2 => "second-round",
                3 => "third-round",
                4 => "fourth-round",
                5 => "fifth-round",
                _ => "first-round"
            };
        }

        if (BracketSize == 128)
        {
            return numberToParse switch
            {
                1 => "first-round",
                2 => "second-round",
                3 => "third-round",
                4 => "fourth-round",
                5 => "fifth-round",
                6 => "sixth-round",
                _ => "first-round"
            };
        }

        return "first-round";
    }
    
    /// <summary>
    /// 
    /// </summary>
    /// <param name="roundNumber"></param>
    private void SetPageParameters(int roundNumber)
    {
        _current = roundNumber - 1;

        if (BracketSize == 4)
        {
            _classForRound = roundNumber switch
            {
                1 => "tb-4-bracket tb-round-1-position tb-4-teams-rows",
                2 => "tb-4-bracket tb-round-2-position tb-4-teams-rows tb-final-game",
                _ => "tb-4-bracket tb-round-1-position tb-4-teams-rows"
            };
        }

        if (BracketSize == 8)
        {
            _classForRound = roundNumber switch
            {
                1 => "tb-8-bracket tb-round-1-position tb-8-teams-rows",
                2 => "tb-8-bracket tb-round-2-position tb-4-teams-rows",
                3 => "tb-8-bracket tb-round-3-position tb-4-teams-rows tb-final-game",
                _ => "tb-8-bracket tb-round-1-position tb-8-teams-rows"
            };
        }

        if (BracketSize == 12)
        {
            _classForRound = roundNumber switch
            {
                1 => "tb-16-bracket tb-round-1-position tb-16-teams-rows",
                2 => "tb-16-bracket tb-round-2-position tb-8-teams-rows",
                3 => "tb-16-bracket tb-round-3-position tb-4-teams-rows",
                4 => "tb-16-bracket tb-round-4-position tb-4-teams-rows tb-final-game",
                _ => "tb-16-bracket tb-round-1-position tb-16-teams-rows"
            };
        }

        if (BracketSize == 16)
        {
            _classForRound = roundNumber switch
            {
                1 => "tb-16-bracket tb-round-1-position tb-16-teams-rows",
                2 => "tb-16-bracket tb-round-2-position tb-8-teams-rows",
                3 => "tb-16-bracket tb-round-3-position tb-4-teams-rows",
                4 => "tb-16-bracket tb-round-4-position tb-4-teams-rows tb-final-game",
                _ => "tb-16-bracket tb-round-1-position tb-16-teams-rows"
            };
        }

        if (BracketSize == 32)
        {
            _classForRound = roundNumber switch
            {
                1 => "tb-32-bracket tb-round-1-position tb-32-teams-rows",
                2 => "tb-32-bracket tb-round-2-position tb-16-teams-rows",
                3 => "tb-32-bracket tb-round-3-position tb-8-teams-rows",
                4 => "tb-32-bracket tb-round-4-position tb-4-teams-rows",
                5 => "tb-32-bracket tb-round-5-position tb-4-teams-rows tb-final-game",
                _ => "tb-32-bracket tb-round-1-position tb-32-teams-rows"
            };
        }

        if (BracketSize == 64)
        {
            _classForRound = roundNumber switch
            {
                1 => "tb-64-bracket tb-round-1-position tb-64-teams-rows",
                2 => "tb-64-bracket tb-round-2-position tb-32-teams-rows",
                3 => "tb-64-bracket tb-round-3-position tb-16-teams-rows",
                4 => "tb-64-bracket tb-round-4-position tb-8-teams-rows",
                5 => "tb-64-bracket tb-round-5-position tb-4-teams-rows",
                6 => "tb-64-bracket tb-round-6-position tb-4-teams-rows tb-final-game",
                _ => "tb-64-bracket tb-round-1-position tb-64-teams-rows"
            };
        }

        if (BracketSize == 128)
        {
            _classForRound = roundNumber switch
            {
                1 => "tb-128-bracket tb-round-1-position tb-128-teams-rows",
                2 => "tb-128-bracket tb-round-2-position tb-64-teams-rows",
                3 => "tb-128-bracket tb-round-3-position tb-32-teams-rows",
                4 => "tb-128-bracket tb-round-4-position tb-16-teams-rows",
                5 => "tb-128-bracket tb-round-5-position tb-8-teams-rows",
                6 => "tb-128-bracket tb-round-6-position tb-4-teams-rows",
                7 => "tb-128-bracket tb-round-7-position tb-4-teams-rows tb-final-game",
                _ => "tb-128-bracket tb-round-1-position tb-128-teams-rows"
            };
        }
    }
}