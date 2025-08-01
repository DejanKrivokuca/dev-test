using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Ignyte.MOTB.RazorComponents.SharedClasses;
using Ignyte.MOTB.RazorComponents.TournamentBracketTwo.EventArguments;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Logging;

namespace Ignyte.MOTB.RazorComponents.TournamentBracketTwo.Components
{
    public partial class BracketDragAndDropPanel: ComponentBase
    {
        /// <summary>
        /// Parent can hook this to know when the user clicked “Reset assignment.”
        /// </summary>
        [Parameter]
        public EventCallback OnResetRequested { get; set; }
        
        [CascadingParameter(Name = "TeamsLogoPathValue")]
        public required string TeamsLogoPath { get; set; }
        private bool IsInteractive { get; set; }

        private readonly DebounceFilterString _teamNameDebounceString = new DebounceFilterString();
        private const int TimerValue = 300;
        private string _renderMode = "unknown";
        private string _searchValue = string.Empty;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="e"></param>
        private void NameOrUsernameClicked(ChangeEventArgs e)
        {
            if (e.Value == null) return;
            if (_teamNameDebounceString.Filter == (string)e.Value) return;

            _teamNameDebounceString.Timer?.Dispose();
            _teamNameDebounceString.Timer = new Timer(async void (_) =>
            {
                try
                {
                    await InvokeAsync(() =>
                    {
                        _teamNameDebounceString.Filter = (string)e.Value;
                        StateInstance.SearchValue = _teamNameDebounceString.Filter;
                        StateHasChanged();
                    });
                }
                catch (Exception ex)
                {
                    Logger.LogError(ex, "Initialization failed.");
                }
            }, null, TimerValue, Timeout.Infinite); // 300ms delay
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override async Task OnInitializedAsync()
        {
            try
            {
                // Every page _must_ initialize the state manager
                await StateManagerInstance.InitializeAsync();

                var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
                _renderMode = localRenderMode.ToString();

                if (localRenderMode is RenderModes.WasmInteractive or RenderModes.ServerInteractive)
                {
                    IsInteractive = true;
                    StateInstance.OnAllDataChanged += StateHasChanged;
                    StateInstance.OnDataChanged += StateInstanceOnDataChanged;
                    StateInstance.OnAllDataReset += StateHasChanged;
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Initialization failed.");
                TNS.ShowError($"Initialization failed: {ex.Message}");
            }
        }

        private void StateInstanceOnDataChanged(object? sender, DataChangedEventArgs e)
        {
            InvokeAsync(StateHasChanged);
        }

        private async Task OnResetClicked()
        {
            // then notify parent
            if (OnResetRequested.HasDelegate)
                await OnResetRequested.InvokeAsync(null);
        }

        /// <summary>
        /// 
        /// </summary>
        private void SearchFilter()
        {
            StateInstance.SearchValue = _searchValue;
        }

        public void Dispose()
        {
            StateInstance.OnAllDataChanged -= StateHasChanged;
            StateInstance.OnDataChanged -= StateInstanceOnDataChanged;
            StateInstance.OnAllDataReset -= StateHasChanged;
        }
    }
}
