using Microsoft.AspNetCore.Components;

namespace Ignyte.MOTB.Blazor.Client.Pages
{
    public partial class Home : ComponentBase
    {
        private string _renderMode = "unknown";
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override async Task OnInitializedAsync()
        {
            await base.OnInitializedAsync();
            // Every page _must_ initialize the state manager
            await StateManagerInstance.InitializeAsync();

            var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
            _renderMode = localRenderMode.ToString();
        }
    }
}
