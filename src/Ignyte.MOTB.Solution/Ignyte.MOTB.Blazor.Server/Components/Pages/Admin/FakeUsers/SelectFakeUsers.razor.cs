using Ignyte.MOTB.Blazor.Client.Services;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Microsoft.AspNetCore.Components;
using Telerik.Blazor.Components;

namespace Ignyte.MOTB.Blazor.Server.Components.Pages.Admin.FakeUsers
{
    public partial class SelectFakeUsers : ComponentBase
    {
        [Parameter]
        public Guid? Key { get; set; }

        private string _renderMode = "unknown";
        public bool IsInteractive { get; set; }
        public TelerikNotification? NotificationReference { get; set; }
        [Parameter]
        [SupplyParameterFromQuery]
        public bool successSave { get; set; } = false;

        public int NumberOfFakeUsers { get; set; } = 0;

        public async Task ClickSave()
        {
            try
            {
                await vmFakeUser.SaveAsync();

                if (vmFakeUser.Exception == null)
                {
                    NavigationManagerInstance
                    .NavigateTo(
                        NavigationManagerInstance
                            .GetUriWithQueryParameters($"/administrator/fakeUsers",
                                new Dictionary<string, object?>
                                {
                                    ["successSave"] = true
                                }));
                }
                else
                {
                    NotificationReference?.ShowError($"FakeUser save failed: {vmFakeUser.ViewModelErrorText}");
                }
            }
            catch
            {
                NotificationReference?.ShowError($"FakeUser create failed: {vmFakeUser.ViewModelErrorText}");
            }
        }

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

            vmFakeUser.ModelPropertyChanged += async (s, e) => await InvokeAsync(() => StateHasChanged());

            await vmFakeUser.RefreshAsync(() => fakeUserPortal.CreateAsync());
        }

        private void CreateFakeUsers()
        {
            if(NumberOfFakeUsers == 0) return;

            Console.WriteLine($"Number of fake entries: {NumberOfFakeUsers}");
        }
    }
}
