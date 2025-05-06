using Ignyte.MOTB.BusinessLayer.Groups;
using Ignyte.MOTB.DataAccess.Groups.Query;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Ignyte.MOTB.RazorComponents.SharedClasses;

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.QuickGrid;
using Newtonsoft.Json;

namespace Ignyte.MOTB.Blazor.Client.Pages.Admin.Dashboard
{
    public partial class Dashboard : CustomComponentBase
    {
        public List<Group> listGroups = new List<Group>();
        public int publicGroupCount = 0;
        public int privateGroupCount = 0;

        [Parameter]
        public Guid? Key { get; set; }
        [CascadingParameter]
        private Task<AuthenticationState>? AuthenticationState { get; set; }
        public bool IsInteractive { get; set; }
        private string _renderMode = "unknown";

        protected override async Task OnInitializedAsync()
        {
            await base.OnInitializedAsync();
            // Every page _must_ initialize the state manager
            await StateManagerInstance.InitializeAsync();

            var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
            _renderMode = localRenderMode.ToString();

            if (localRenderMode is RenderModes.WasmInteractive or RenderModes.ServerInteractive)
            {
                IsInteractive = true;

                listGroups = (await groupListPortal.FetchAsync()).ToList();
                publicGroupCount = listGroups.Count(g => g.IsPublic == true);
                privateGroupCount = listGroups.Count(g => g.IsPublic == false);
                await vmAdministratorDashboardList.RefreshAsync(() => administratorDashboardListPortal.FetchAsync());
            }
        }
    }
}
