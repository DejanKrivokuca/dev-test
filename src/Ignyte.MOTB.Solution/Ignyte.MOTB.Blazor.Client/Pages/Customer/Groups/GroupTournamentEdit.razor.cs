using Ignyte.MOTB.BusinessLayer.Groups;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Telerik.Blazor.Components;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Ignyte.MOTB.Blazor.Client.Services;

namespace Ignyte.MOTB.Blazor.Client.Pages.Customer.Groups
{
    public partial class GroupTournamentEdit : ComponentBase
    {
        public List<Group> listGroups = new List<Group>();
        public string WarningMessage { get; set; } = "";

        public Guid? gameTypeKey { get; set; }
        public string? gameTypeName { get; set; }

        public Guid? tournamentKey { get; set; }
        public string? tournamentName { get; set; }


        [Parameter]
        public Guid? Key { get; set; }

        [CascadingParameter]
        private Task<AuthenticationState>? AuthenticationState { get; set; }
        public bool IsInteractive { get; set; }
        private string _renderMode = "unknown";

        public TelerikNotification? NotificationReference { get; set; }
        [Parameter]
        [SupplyParameterFromQuery]
        public string? success { get; set; }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="firstRender"></param>
        /// <returns></returns>
        protected override Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
                _renderMode = localRenderMode.ToString();
                if (localRenderMode is RenderModes.WasmInteractive or RenderModes.ServerInteractive)
                {
                    IsInteractive = true;
                    if (localRenderMode is RenderModes.ServerInteractive)
                    {
                        StateHasChanged();
                    }
                }
            }

            return Task.CompletedTask;
        }

        protected override async Task OnInitializedAsync()
        {
            // Every page _must_ initialize the state manager
            await StateManagerInstance.InitializeAsync();

            var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
            _renderMode = localRenderMode.ToString();

            var groupToTournament = await groupToTournamentEditPortal.FetchAsync(Key);
tournamentKey = groupToTournament.TTournamentKey;
            gameTypeKey = groupToTournament.TGameTypeKey;
            
            var gameTypeItem = await gameTypePortal.FetchAsync(gameTypeKey);
            gameTypeName = gameTypeItem.Name;

            var tournamentItem = await tournamentPortal.FetchAsync(tournamentKey);
            tournamentName = tournamentItem.Name;

            groupToTournamentViewModel.Saved += () => NavigationManagerInstance.NavigateTo("/customer/dashboard?success=true");
            groupToTournamentViewModel.ModelPropertyChanged += async (s, e) => await InvokeAsync(() => StateHasChanged());

            if (success == "true")
            {
                NotificationReference?.ShowSuccess("Successfully added Group to Tournament");
            }

            await groupToTournamentViewModel.RefreshAsync(() => groupToTournamentEditPortal.FetchAsync(Key));
        }

        public void AddNotification(string state)
        {
            switch (state)
            {
                case "error":
                    NotificationReference?.ShowError("Failed to save group");
                    break;
                case "success":
                    NotificationReference?.ShowSuccess("Successfully saved group");
                    break;
                default:
                    break;
            }
        }
    }
}
