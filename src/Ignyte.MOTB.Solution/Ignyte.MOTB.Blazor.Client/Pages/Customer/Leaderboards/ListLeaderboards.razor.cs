using Microsoft.AspNetCore.Components;

namespace Ignyte.MOTB.Blazor.Client.Pages.Customer.Leaderboards
{
    public partial class ListLeaderboards
    {
        private bool _isIndividualView = true;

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

        private void OnViewChange(ChangeEventArgs e)
        {
            _isIndividualView = e.Value?.ToString() == "individual";
        }
    }
}
