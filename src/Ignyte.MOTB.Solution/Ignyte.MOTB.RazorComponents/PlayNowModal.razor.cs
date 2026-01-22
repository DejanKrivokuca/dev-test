using Csla;

using Ignyte.MOTB.BusinessLayer.GroupToTournaments;
using Ignyte.MOTB.BusinessLayer.GroupToTournamentViews;
using Ignyte.MOTB.DataAccess.GroupToTournaments.Query;
using Ignyte.MOTB.RazorComponents.SharedClasses;

using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace Ignyte.MOTB.RazorComponents;

public partial class PlayNowModal : ComponentBase
{
    /// <summary>
    /// The tournament key to fetch entry types for
    /// </summary>
    [Parameter] public Guid TournamentKey { get; set; }

    /// <summary>
    /// Controls the visibility of the modal
    /// </summary>
    [Parameter] public bool Visible { get; set; }

    /// <summary>
    /// Callback when visibility changes (for two-way binding)
    /// </summary>
    [Parameter] public EventCallback<bool> VisibleChanged { get; set; }

    private bool _isVisible;
    private bool _isLoading;
    private List<GroupToTournament>? _entryTypes;
    private GroupToTournament? _selectedEntryType;

    protected override async Task OnParametersSetAsync()
    {
        if (Visible && !_isVisible)
        {
            // Modal is opening
            _isVisible = true;
            await LoadEntryTypesAsync();
        }
        else if (!Visible && _isVisible)
        {
            // Modal is closing
            _isVisible = false;
            _selectedEntryType = null;
        }
    }

    private async Task LoadEntryTypesAsync()
    {
        _isLoading = true;
        _entryTypes = null;
        _selectedEntryType = null;
        StateHasChanged();

        try
        {
            var criteria = new GroupToTournamentListQueryPageObject
            {
                TournamentKeySearchTerm = TournamentKey,
                GroupIsSystemSearchTerm = true
            };

            string mainViewJsonData = JsonConvert.SerializeObject(criteria);
            await vmView.RefreshAsync(() => groupToTournamentListPortal.FetchAsync(mainViewJsonData, ""));

            _entryTypes = vmView.Model.ToList();

            // Auto-select if only one entry type
            if (_entryTypes.Count == 1)
            {
                _selectedEntryType = _entryTypes.First();
            }
        }
        catch (Exception ex)
        {
            Logger.LogError(@"Error loading entry types: {ExceptionObject}", ex.Message);
            _entryTypes = new List<GroupToTournament>();
        }
        finally
        {
            _isLoading = false;
            StateHasChanged();
        }
    }

    private void SelectEntryType(GroupToTournament entryType)
    {
        _selectedEntryType = entryType;
        StateHasChanged();
    }

    private async Task CloseModal()
    {
        _isVisible = false;
        _selectedEntryType = null;
        await VisibleChanged.InvokeAsync(false);
    }

    private void ContinueToEntry()
    {
        if (_selectedEntryType == null) return;

        string url = _selectedEntryType.GameTypeName switch
        {
            Constants.Entry.Name.Traditional => $"/customer/traditionalEntry?groupToTournamentId={_selectedEntryType.Key}",
            Constants.Entry.Name.Fantasy => $"/customer/fantasyEntry?groupToTournamentId={_selectedEntryType.Key}",
            Constants.Entry.Name.RandomPick => $"/customer/randomPickEntry?groupToTournamentId={_selectedEntryType.Key}",
            _ => $"/customer/randomPickEntry?groupToTournamentId={_selectedEntryType.Key}"
        };

        NavigationManagerInstance.NavigateTo(url);
    }
}
