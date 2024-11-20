using Ignyte.MOTB.Blazor.Client.Entities;
using Ignyte.MOTB.Blazor.Client.RenderModeElements;
using Ignyte.MOTB.BusinessLayer.Groups;
using Ignyte.MOTB.DataAccess.Groups.Query;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.QuickGrid;
using Newtonsoft.Json;

namespace Ignyte.MOTB.Blazor.Client.Pages.Customer.Dashboard
{
    public partial class Dashboard : ComponentBase
    {
        public List<Group> listGroups = new List<Group>();
        public List<Group> listGroupsMemberCount = new List<Group>();
        public int publicGroupCount = 0;
        public int privateGroupCount = 0;

        public bool IsInteractive { get; set; }
        private string _renderMode = "unknown";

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

            listGroups = (await groupToUserListPortal.FetchAsync(EntityConstants.TIdentityUserId)).ToList();
        }
    }
}
