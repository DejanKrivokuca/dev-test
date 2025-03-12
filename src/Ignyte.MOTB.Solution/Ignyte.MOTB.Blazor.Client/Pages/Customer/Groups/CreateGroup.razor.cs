using Ignyte.MOTB.BusinessLayer.GameTypes;
using Ignyte.MOTB.BusinessLayer.Groups;
using Ignyte.MOTB.BusinessLayer.GroupToTournaments;
using Ignyte.MOTB.BusinessLayer.Tournaments;
using Ignyte.MOTB.DataAccess.GroupToTournaments;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Ignyte.MOTB.RazorComponents.SharedClasses;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Telerik.Blazor.Components;

namespace Ignyte.MOTB.Blazor.Client.Pages.Customer.Groups
{
    public partial class CreateGroup : ComponentBase
    {
        public List<Group> listGroups = new List<Group>();
        public List<Tournament> listTournaments = new List<Tournament>();
        public List<GameType> listGameTypes = new List<GameType>();
        public List<GroupToTournament> groupToTournament = new List<GroupToTournament>();

        private Guid? SelectedTournamentKey { get; set; }
        private Guid? SelectedGameTypeKey { get; set; }

        [Parameter]
        public Guid? Key { get; set; }

        public bool IsInteractive { get; set; }
        private string _renderMode = "unknown";

        public TelerikNotification? NotificationReference { get; set; }

        private async Task DeleteGroup(Guid? key)
        {
            if (CurrentGroupState == GroupState.Public)
            {
                if (key == null) return;
                vmGroupToTournament.Model.Delete();
                await vmGroupToTournament.SaveAsync();
            }
            else
            {
                if (key == null) return;
                vmGroup.Model.Delete();
                await vmGroup.SaveAsync();
            }                
        }

        public enum GroupState { Public, Private }

        public GroupState CurrentGroupState { get; set; }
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
            await base.OnInitializedAsync();
            CurrentGroupState = GroupState.Private;
            // Every page _must_ initialize the state manager
            await StateManagerInstance.InitializeAsync();

            var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
            _renderMode = localRenderMode.ToString();

            vmGroupToTournament.Saved += () => NavigationManagerInstance.NavigateTo("/customer/dashboard");
            vmGroupToTournament.ModelPropertyChanged += async (s, e) => await InvokeAsync(() => StateHasChanged());

            listGroups = (await groupListPortal.FetchAsync()).ToList();

            await vmGroup.RefreshAsync(() => groupCreatePortal.CreateAsync());
            await vmGroupToTournament.RefreshAsync(() => groupToTournamentPortal.CreateAsync());
        }

        public void PublicChecked()
        {
            vmGroupToTournament.Model.IsPublic = true;
            vmGroup.Model.IsPublic = false;
            CurrentGroupState = GroupState.Public;
        }
        public void PrivateChecked()
        {
            vmGroupToTournament.Model.IsPublic = false;
            vmGroup.Model.IsPublic = true;
            CurrentGroupState = GroupState.Private;
        }
    }
}
