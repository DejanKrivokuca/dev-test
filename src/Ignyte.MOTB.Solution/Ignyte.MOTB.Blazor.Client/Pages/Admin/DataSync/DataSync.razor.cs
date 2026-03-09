using Ignyte.MOTB.BusinessLayer.DataSync;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Microsoft.AspNetCore.Components;

namespace Ignyte.MOTB.Blazor.Client.Pages.Admin.DataSync;

public partial class DataSync : ComponentBase
{
    private bool _isInteractive;
    private string _renderMode = "unknown";
    private bool _isLoading;
    private string _loadingTab = "";
    private string? _activeTabId;

    // Season selection
    private readonly List<string> _seasons =
    [
        "2025-26", "2024-25", "2023-24", "2022-23"
    ];
    private string? _selectedSeason = "2025-26";

    // Conference state
    private DataSyncConferencePreviewList? _conferencePreview;
    private string _conferenceSyncMessage = "";

    // Team state
    private DataSyncTeamPreviewList? _teamPreview;
    private string _teamSyncMessage = "";

    // Game state
    private DataSyncGamePreviewList? _gamePreview;
    private string _gameSyncMessage = "";

    // Standing state
    private DataSyncStandingPreviewList? _standingPreview;
    private string _standingSyncMessage = "";

    protected override async Task OnInitializedAsync()
    {
        try
        {
            await StateManagerInstance.InitializeAsync();

            var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
            _renderMode = localRenderMode.ToString();

            if (localRenderMode is RenderModes.WasmInteractive or RenderModes.ServerInteractive)
            {
                _isInteractive = true;
            }
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Initialization failed.");
            TNS.ShowError($"Initialization failed: {ex.Message}");
        }
    }

    #region Conference

    private async Task PreviewConferences()
    {
        try
        {
            _isLoading = true;
            _loadingTab = "conferences-preview";
            _conferenceSyncMessage = "";
            StateHasChanged();

            _conferencePreview = await conferencePreviewPortal.FetchAsync(_selectedSeason!);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Conference preview failed.");
            TNS.ShowError($"Conference preview failed: {ex.Message}");
        }
        finally
        {
            _isLoading = false;
            _loadingTab = "";
            StateHasChanged();
        }
    }

    private async Task SyncConferences()
    {
        try
        {
            _isLoading = true;
            _loadingTab = "conferences-sync";
            StateHasChanged();

            var cmd = await syncConferencesPortal.CreateAsync();
            cmd.Season = _selectedSeason!;
            cmd = await syncConferencesPortal.ExecuteAsync(cmd);

            _conferenceSyncMessage = cmd.ResultMessage;
            TNS.ShowSuccess(_conferenceSyncMessage);

            // Refresh preview
            _conferencePreview = await conferencePreviewPortal.FetchAsync(_selectedSeason!);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Conference sync failed.");
            TNS.ShowError($"Conference sync failed: {ex.Message}");
        }
        finally
        {
            _isLoading = false;
            _loadingTab = "";
            StateHasChanged();
        }
    }

    #endregion

    #region Teams

    private async Task PreviewTeams()
    {
        try
        {
            _isLoading = true;
            _loadingTab = "teams-preview";
            _teamSyncMessage = "";
            StateHasChanged();

            _teamPreview = await teamPreviewPortal.FetchAsync(_selectedSeason!);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Team preview failed.");
            TNS.ShowError($"Team preview failed: {ex.Message}");
        }
        finally
        {
            _isLoading = false;
            _loadingTab = "";
            StateHasChanged();
        }
    }

    private async Task SyncTeams()
    {
        try
        {
            _isLoading = true;
            _loadingTab = "teams-sync";
            StateHasChanged();

            var cmd = await syncTeamsPortal.CreateAsync();
            cmd.Season = _selectedSeason!;
            cmd = await syncTeamsPortal.ExecuteAsync(cmd);

            _teamSyncMessage = cmd.ResultMessage;
            TNS.ShowSuccess(_teamSyncMessage);

            _teamPreview = await teamPreviewPortal.FetchAsync(_selectedSeason!);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Team sync failed.");
            TNS.ShowError($"Team sync failed: {ex.Message}");
        }
        finally
        {
            _isLoading = false;
            _loadingTab = "";
            StateHasChanged();
        }
    }

    #endregion

    #region Games

    private async Task PreviewGames()
    {
        try
        {
            _isLoading = true;
            _loadingTab = "games-preview";
            _gameSyncMessage = "";
            StateHasChanged();

            _gamePreview = await gamePreviewPortal.FetchAsync(_selectedSeason!);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Game preview failed.");
            TNS.ShowError($"Game preview failed: {ex.Message}");
        }
        finally
        {
            _isLoading = false;
            _loadingTab = "";
            StateHasChanged();
        }
    }

    private async Task SyncGames()
    {
        try
        {
            _isLoading = true;
            _loadingTab = "games-sync";
            StateHasChanged();

            var cmd = await syncGamesPortal.CreateAsync();
            cmd.Season = _selectedSeason!;
            cmd = await syncGamesPortal.ExecuteAsync(cmd);

            _gameSyncMessage = cmd.ResultMessage;
            TNS.ShowSuccess(_gameSyncMessage);

            _gamePreview = await gamePreviewPortal.FetchAsync(_selectedSeason!);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Game sync failed.");
            TNS.ShowError($"Game sync failed: {ex.Message}");
        }
        finally
        {
            _isLoading = false;
            _loadingTab = "";
            StateHasChanged();
        }
    }

    #endregion

    #region Standings

    private async Task PreviewStandings()
    {
        try
        {
            _isLoading = true;
            _loadingTab = "standings-preview";
            _standingSyncMessage = "";
            StateHasChanged();

            _standingPreview = await standingPreviewPortal.FetchAsync(_selectedSeason!);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Standing preview failed.");
            TNS.ShowError($"Standing preview failed: {ex.Message}");
        }
        finally
        {
            _isLoading = false;
            _loadingTab = "";
            StateHasChanged();
        }
    }

    private async Task SyncStandings()
    {
        try
        {
            _isLoading = true;
            _loadingTab = "standings-sync";
            StateHasChanged();

            var cmd = await syncStandingsPortal.CreateAsync();
            cmd.Season = _selectedSeason!;
            cmd = await syncStandingsPortal.ExecuteAsync(cmd);

            _standingSyncMessage = cmd.ResultMessage;
            TNS.ShowSuccess(_standingSyncMessage);

            _standingPreview = await standingPreviewPortal.FetchAsync(_selectedSeason!);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Standing sync failed.");
            TNS.ShowError($"Standing sync failed: {ex.Message}");
        }
        finally
        {
            _isLoading = false;
            _loadingTab = "";
            StateHasChanged();
        }
    }

    #endregion
}
