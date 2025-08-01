using Ignyte.MOTB.RazorComponents.RenderModeElements;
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

    private Dictionary<(int RoundNumber, int VirtualGameNumber), BracketGameScoresWinners> _bracketGameReferences =
        new();

    private int _current = 0;
    private string _classForRound = "tb-16-first-round";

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
            StateInstance.SetMobileGameReferences(_bracketGameReferences);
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

            StateInstance.LoadDataScoresWinners(CurrentBracketData, BracketSize);
            StateInstance.ClearTeamSlotData();
            
            // assume Rounds is already populated at this point
            var cumulative = 0;
            foreach (var r in Rounds.OrderBy(r => r.RoundNumber))
            {
                _roundOffsets[r.RoundNumber] = cumulative;
                cumulative += r.Games.Count * 2;
            }

            _loaded = true;
            SetPageParameters(1);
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
        if (newIndex >= 0 && newIndex < Rounds.Count)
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