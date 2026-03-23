using Csla.Blazor;

using Ignyte.MOTB.Blazor.Client.Services;
using Ignyte.MOTB.BusinessLayer.Brackets;
using Ignyte.MOTB.BusinessLayer.Commands;
using Ignyte.MOTB.BusinessLayer.Games;
using Ignyte.MOTB.BusinessLayer.Tournaments;
using Ignyte.MOTB.BusinessLayer.TournamentToTeams;
using Ignyte.MOTB.DataAccess.Games.Query;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Ignyte.MOTB.RazorComponents.SharedClasses;

using iSolutions.TournamentBracket.SharedClasses;

using Microsoft.AspNetCore.Components;

using Newtonsoft.Json;
using BracketData = iSolutions.TournamentBracket.SharedClasses.BracketData;
using Constants = Ignyte.MOTB.RazorComponents.SharedClasses.Constants;

namespace Ignyte.MOTB.Blazor.Client.Pages.Admin.TournamentBrackets;

public partial class TournamentBracketHTMLCreate : CustomComponentBase
{
    [Inject] protected Csla.IDataPortal<GameList> gameListPortal { get; set; } = default!;
    [Inject] protected ViewModel<GameList> gameListVM { get; set; } = default!;
    [Inject] protected Csla.IDataPortal<Tournament> tournamentPortal { get; set; } = default!;
    [Inject] protected Csla.IDataPortal<TournamentToTeamList> tournamentToTeamListPortal { get; set; } = default!;
    [Inject] protected Csla.IDataPortal<BusinessLayer.Games.Game> gamePortal { get; set; } = default!;
    [Inject] protected ViewModel<BusinessLayer.Games.Game> gameVM { get; set; } = default!;
    [Inject] protected Csla.IDataPortal<Bracket> bracketPortal { get; set; } = default!;
    [Inject] protected ViewModel<Bracket> bracketViewModel { get; set; } = default!;
    [Inject] protected Csla.IDataPortal<SwapTeamCommand> swapTeamCommandPortal { get; set; } = default!;

    [Parameter] public Guid? Key { get; set; }

    [SupplyParameterFromQuery(Name = "swapSuccess")]
    public bool SwapSuccess { get; set; }

    private Tournament? _tournament;

    private bool _bracketSizeNotValid = true;
    private bool IsInteractive { get; set; }
    private string _renderMode = "unknown";

    private BracketData? CurrentBracketData { get; set; }
    private iSolutions.TournamentBracket.Components.Bracket _bracketReference = new iSolutions.TournamentBracket.Components.Bracket();

    protected override async Task OnInitializedAsync()
    {
        // Every page _must_ initialize the state manager
        await StateManagerInstance.InitializeAsync();

        var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
        _renderMode = localRenderMode.ToString();

        if (localRenderMode is RenderModes.WasmInteractive or RenderModes.ServerInteractive)
        {
            IsInteractive = true;

            _tournament = await tournamentPortal.FetchAsync(Key);
            _bracketSizeNotValid = !IsPowerOfTwo(_tournament.BracketSize);
            if (_bracketSizeNotValid) TNS.ShowError("Bracket size must be a power of two (e.g., 2, 4, 8, 16, 32, etc.).");
            await gameListVM.RefreshAsync(() => gameListPortal.FetchAsync(_tournament.MasterTBracketKey));
            var tournamentTeams = await tournamentToTeamListPortal.FetchAsync(Key);

            CurrentBracketData = new BracketData()
            {
                BracketKey = _tournament.MasterTBracketKey,
                BracketType = BracketSizeToType.GetBracketType(_tournament.BracketSize),
                ShowTeamRecords = _tournament.OfficialTraditionalTournamentShowTeamRecords,
                Games = gameListVM.Model.Select(g => new iSolutions.TournamentBracket.Models.Game
                {
                    Key = g.Key ?? Guid.Empty,
                    Team1TTeamKey = g.Team1TTeamKey,
                    Team2TTeamKey = g.Team2TTeamKey,
                    Team1PreviousTGameKey = g.Team1PreviousTGameKey,
                    Team2PreviousTGameKey = g.Team2PreviousTGameKey,
                    WinnerTTeamKey = g.WinnerTTeamKey,
                    Team1Score = g.Team1Score,
                    Team2Score = g.Team2Score,
                    RoundNumber = g.RoundNumber,
                    GameNumber = g.GameNumber
                }).ToList(),
                Teams = tournamentTeams.Select(tt => new iSolutions.TournamentBracket.Models.Team
                {
                    Key = tt.TTeamKey,
                    Name = tt.TeamName,
                    ShortName = tt.TeamShortName,
                    Seed = tt.Seed,
                    OverallRecord = tt.OverallRecord,
                    ConferenceRecord = tt.ConferenceRecord,
                    Icon = UrlService.GetTeamLogoUrl(tt.TeamIcon)
                }).ToList()
            };
        }
    }

    protected override Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender && SwapSuccess)
        {
            TNS.ShowSuccess(Localizer["Success_TeamSwap"].Value);
        }

        return base.OnAfterRenderAsync(firstRender);
    }

    /// <summary>
    ///
    /// </summary>
    /// <returns></returns>
    private int GetBracketSize()
    {
        return _tournament?.BracketSize ?? 0;
    }

    private bool IsPowerOfTwo(int? number)
    {
        if (number == null) return false;
        return number.Value > 0 && ((number.Value & (number.Value - 1)) == 0);
    }

    /// <summary>
    /// 
    /// </summary>
    private void GoToTournament()
    {
        if (Key == Guid.Empty) return;
        NavigationManagerInstance.NavigateTo($"/administrator/edittournament/{Key}");
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    private async Task SaveBracket()
    {
        // ValueTuple
        var dict = new Dictionary<(int RoundNumber, int GameNumber), Guid?>();
        if (CurrentBracketData == null)
        {
            TNS.ShowError("Bracket data is null. Please ensure the bracket is properly initialized.");
            return;
        }

        if (_tournament != null)
        {
            await gameListVM.RefreshAsync(() => gameListPortal.FetchAsync(CurrentBracketData.BracketKey));
            foreach (var game in gameListVM.Model)
            {
                dict[(game.RoundNumber, game.GameNumber)] = game.Key;
            }
            await InsertUpdateGamesInDB(dict, CurrentBracketData);
            await ConnectGamesParentChild(dict, CurrentBracketData);

            TNS.ShowSuccess($"Bracket is saved.");
        }
        else
        {
            TNS.ShowError("Tournament data not found.");
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="dict"></param>
    /// <param name="currentBracketData"></param>
    /// <returns></returns>
    private async Task ConnectGamesParentChild(Dictionary<(int RoundNumber, int GameNumber), Guid?> dict, iSolutions.TournamentBracket.SharedClasses.BracketData currentBracketData)
    {
        var links = BracketGameLinker.ComputeParentChildLinks(dict);

        foreach (var link in links)
        {
            await gameVM.RefreshAsync(() => gamePortal.FetchAsync(link.GameKey));

            if (gameVM.Model.Team1PreviousTGameKey != null && gameVM.Model.Team2PreviousTGameKey != null) continue;

            gameVM.Model.Team1PreviousTGameKey = link.Team1PreviousGameKey;
            gameVM.Model.Team2PreviousTGameKey = link.Team2PreviousGameKey;
            await gameVM.SaveAsync();

            var game = currentBracketData.Games.FirstOrDefault(g => g.Key == link.GameKey);

            if (game == null) continue;

            game.Team1PreviousTGameKey = link.Team1PreviousGameKey;
            game.Team2PreviousTGameKey = link.Team2PreviousGameKey;
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="dict"></param>
    /// <param name="currentBracketData"></param>
    /// <returns></returns>
    private async Task InsertUpdateGamesInDB(Dictionary<(int RoundNumber, int GameNumber), Guid?> dict, iSolutions.TournamentBracket.SharedClasses.BracketData currentBracketData)
    {
        foreach (var gameBracketData in currentBracketData.Games)
        {
            var existingGame = gameListVM.Model?.FirstOrDefault(game =>
                game.TBracketKey == currentBracketData.BracketKey &&
                game.GameNumber == gameBracketData.GameNumber &&
                game.RoundNumber == gameBracketData.RoundNumber);

            if (existingGame != null)
            {
                await gameVM.RefreshAsync(() => gamePortal.FetchAsync(existingGame.Key));

                gameVM.Model.Team1TTeamKey = gameBracketData.Team1TTeamKey;
                gameVM.Model.Team2TTeamKey = gameBracketData.Team2TTeamKey;
                gameVM.Model.Team1PreviousTGameKey = gameBracketData.Team1PreviousTGameKey;
                gameVM.Model.Team2PreviousTGameKey = gameBracketData.Team2PreviousTGameKey;
                gameVM.Model.WinnerTTeamKey = gameBracketData.WinnerTTeamKey;
                gameVM.Model.Team1Score = gameBracketData.Team1Score;
                gameVM.Model.Team2Score = gameBracketData.Team2Score;
                gameVM.Model.DateTimeStart = DateTime.Now;

                await gameVM.SaveAsync();
            }
            else
            {
                await gameVM.RefreshAsync(() => gamePortal.CreateAsync());
                gameVM.Model.TBracketKey = currentBracketData.BracketKey;
                gameVM.Model.RoundNumber = gameBracketData.RoundNumber;
                gameVM.Model.GameNumber = gameBracketData.GameNumber;
                gameVM.Model.Team1TTeamKey = gameBracketData.Team1TTeamKey;
                gameVM.Model.Team2TTeamKey = gameBracketData.Team2TTeamKey;
                gameVM.Model.DateTimeStart = DateTime.Now;

                await gameVM.SaveAsync();

                var countryListQueryPageObject = new GameListQueryPageObject()
                {
                    Skip = 0,
                    Take = int.MaxValue,
                    MasterBracketKeySearchTerm = currentBracketData.BracketKey,
                    RoundNumberSearchTerm = gameBracketData.RoundNumber,
                    GameNumberSearchTerm = gameBracketData.GameNumber
                };

                var jsonData = JsonConvert.SerializeObject(countryListQueryPageObject);
                await gameListVM.RefreshAsync(() => gameListPortal.FetchAsync(jsonData, ""));

                if (gameListVM.Model != null)
                {
                    dict[(gameBracketData.RoundNumber, gameBracketData.GameNumber)] = gameListVM.Model[0].Key;
                }
            }
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="key"></param>
    /// <param name="bracketMode"></param>
    /// <exception cref="ArgumentOutOfRangeException"></exception>
    private void GoToTournamentBracketHTML(Guid? key, BracketMode bracketMode)
    {
        if (key == null) return;

        switch (bracketMode)
        {
            case BracketMode.Create:
                NavigationManagerInstance.NavigateTo($"/administrator/tournamentbrackethtml/create/{key}");
                break;
            case BracketMode.Edit:
                NavigationManagerInstance.NavigateTo($"/administrator/tournamentbrackethtml/edit/{key}");
                break;
            case BracketMode.View:
                NavigationManagerInstance.NavigateTo($"/administrator/tournamentbrackethtml/view/{key}");
                break;
            case BracketMode.ScoresWinners:
                NavigationManagerInstance.NavigateTo($"/administrator/tournamentbrackethtml/scoreswinners/{key}");
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(bracketMode), bracketMode, null);
        }
    }

    /// <summary>
    ///
    /// </summary>
    private void GoToPickWinners()
    {
        if (Key == Guid.Empty) return;
        NavigationManagerInstance.NavigateTo($"/administrator/tournamentbracket/winnerselection/{Key}");
    }

    #region Change Team Dialog

    private bool _isChangeTeamDialogVisible;
    private bool _isSwapping;
    private Guid? _selectedUsedTeamKey;
    private Guid? _selectedUnusedTeamKey;
    private List<TeamDropdownItem> _usedTeams = new();
    private List<TeamDropdownItem> _unusedTeams = new();

    private bool CanSwap => _selectedUsedTeamKey.HasValue
                            && _selectedUsedTeamKey != Guid.Empty
                            && _selectedUnusedTeamKey.HasValue
                            && _selectedUnusedTeamKey != Guid.Empty;

    private void OpenChangeTeamDialog()
    {
        if (CurrentBracketData == null) return;

        var teamsInGames = CurrentBracketData.Games
            .SelectMany(g => new[] { g.Team1TTeamKey, g.Team2TTeamKey })
            .Where(k => k.HasValue && k.Value != Guid.Empty)
            .Select(k => k!.Value)
            .ToHashSet();

        _usedTeams = CurrentBracketData.Teams
            .Where(t => teamsInGames.Contains(t.Key))
            .OrderBy(t => t.Name)
            .Select(t => new TeamDropdownItem { Key = t.Key, Name = t.Name })
            .ToList();

        // Unused = all tournament teams not in bracket games
        // CurrentBracketData.Teams may already have RemoveTeamsInGames applied,
        // so unused teams are those in the full tournament list but not in games.
        // We need to rebuild from all tournament teams.
        var allTeamKeys = CurrentBracketData.Teams.Select(t => t.Key).ToHashSet();
        // Teams list includes both used and unused in Create mode before RemoveTeamsInGames
        _unusedTeams = CurrentBracketData.Teams
            .Where(t => !teamsInGames.Contains(t.Key))
            .OrderBy(t => t.Name)
            .Select(t => new TeamDropdownItem { Key = t.Key, Name = t.Name })
            .ToList();

        _selectedUsedTeamKey = null;
        _selectedUnusedTeamKey = null;
        _isChangeTeamDialogVisible = true;
    }

    private void CloseChangeTeamDialog()
    {
        if (_isSwapping) return;
        _isChangeTeamDialogVisible = false;
    }

    private async Task ExecuteSwapTeam()
    {
        if (!CanSwap || _tournament == null || Key == null) return;

        _isSwapping = true;

        try
        {
            var command = await swapTeamCommandPortal.ExecuteAsync(
                Key.Value, _selectedUsedTeamKey!.Value, _selectedUnusedTeamKey!.Value);

            if (command.Success)
            {
                NavigationManagerInstance.NavigateTo(
                    NavigationManagerInstance.GetUriWithQueryParameters(
                        $"/administrator/tournamentbrackethtml/create/{Key}",
                        new Dictionary<string, object?> { ["swapSuccess"] = true }),
                    forceLoad: true);
                return;
            }
            else
            {
                TNS.ShowError(Localizer["Error_TeamSwapFailed"].Value);
                Logger.LogError("Team swap failed command not successful");
            }
        }
        catch (Exception ex)
        {
            TNS.ShowError($"{Localizer["Error_TeamSwapFailed"].Value}: {ex.Message}");
            Logger.LogError("Team swap failed: {ExceptionObject}", ex);
        }

        _isSwapping = false;
        _isChangeTeamDialogVisible = false;
    }

    public class TeamDropdownItem
    {
        public Guid Key { get; set; }
        public string Name { get; set; } = string.Empty;
    }

    #endregion
}