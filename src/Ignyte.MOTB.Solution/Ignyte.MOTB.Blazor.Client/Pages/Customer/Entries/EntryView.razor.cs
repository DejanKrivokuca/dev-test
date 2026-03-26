using Ignyte.MOTB.BusinessLayer.Entries;
using Ignyte.MOTB.BusinessLayer.GroupToTournaments;
using Ignyte.MOTB.BusinessLayer.Tournaments;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Ignyte.MOTB.RazorComponents.SharedClasses;
using EntryConstants = Ignyte.MOTB.RazorComponents.SharedClasses.Constants.Entry;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace Ignyte.MOTB.Blazor.Client.Pages.Customer.Entries
{
    public partial class EntryView : CustomComponentBase
    {
        [Parameter] public Guid? Key { get; set; }

        private Entry? _entry;
        private Tournament? _tournament;
        private bool IsInteractive { get; set; }
        private string _renderMode = "unknown";

        protected override async Task OnInitializedAsync()
        {
            await StateManagerInstance.InitializeAsync();
            await base.OnInitializedAsync();

            var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
            _renderMode = localRenderMode.ToString();

            if (localRenderMode is RenderModes.WasmInteractive or RenderModes.ServerInteractive)
            {
                IsInteractive = true;

                if (Key != null)
                {
                    _entry = await entryPortal.FetchAsync(Key);

                    if (_entry?.TGroupToTournamentKey != null)
                    {
                        var groupToTournament = await groupToTournamentPortal.FetchAsync(_entry.TGroupToTournamentKey);
                        _tournament = await tournamentPortal.FetchAsync(groupToTournament.TTournamentKey);
                    }
                }
            }
        }

        private async Task GoBack()
        {
            await jsRuntime.InvokeVoidAsync("history.back");
        }

        private string GetGameMode()
        {
            return _entry?.Type switch
            {
                EntryConstants.Name.Traditional => EntryConstants.Name.Traditional,
                EntryConstants.Name.Fantasy => EntryConstants.Name.Fantasy,
                EntryConstants.Name.RandomPickNoSpace => EntryConstants.Name.RandomPick,
                _ => _entry?.Type ?? string.Empty
            };
        }
    }
}
