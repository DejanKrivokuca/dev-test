using Ignyte.MOTB.BusinessLayer.GameTypes;
using Ignyte.MOTB.BusinessLayer.Groups;
using Ignyte.MOTB.BusinessLayer.GroupToTournaments;
using Ignyte.MOTB.BusinessLayer.Tournaments;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Ignyte.MOTB.RazorComponents.SharedClasses;
using Microsoft.AspNetCore.Components;

namespace Ignyte.MOTB.Blazor.Client.Pages.Customer.Groups
{
    public partial class CreateGroup : CustomComponentBase
    {
        public bool IsInteractive { get; set; }
        private string _renderMode = "unknown";


        public enum GroupState { Public, Private }

        public GroupState CurrentGroupState { get; set; }


        protected override async Task OnInitializedAsync()
        {
            await base.OnInitializedAsync();
            CurrentGroupState = GroupState.Private;
            // Every page _must_ initialize the state manager
            await StateManagerInstance.InitializeAsync();

            var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
            _renderMode = localRenderMode.ToString();

            if (localRenderMode is RenderModes.WasmInteractive or RenderModes.ServerInteractive)
            {
                IsInteractive = true;
            }
        }

        public void PublicChecked()
        {
            CurrentGroupState = GroupState.Public;
        }
        public void PrivateChecked()
        {
            CurrentGroupState = GroupState.Private;
        }

    }
}
