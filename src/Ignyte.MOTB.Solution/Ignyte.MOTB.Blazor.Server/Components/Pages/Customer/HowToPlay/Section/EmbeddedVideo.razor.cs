using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace Ignyte.MOTB.Blazor.Server.Components.Pages.Customer.HowToPlay.Section
{
    public partial class EmbeddedVideo
    {
        private readonly string _key = Guid.NewGuid().ToString("N");
        private readonly string _id = $"embededvideo_{Guid.NewGuid().ToString("N")}";

        [Parameter] public string Poster { get; set; } = "";
        [Parameter] public string Src { get; set; } = "";
        [Parameter] public string WebmSrc { get; set; } = "";

        // Prevent rerenders AFTER first render
        protected override bool ShouldRender() => !_rendered;

        private bool _rendered;

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (_rendered)
                return;

            try
            {
                await JS.InvokeVoidAsync("motbVideoDiagnostics.register", _id);
                _rendered = true;
            }
            catch (InvalidOperationException)
            {
                // JS runtime not available during prerender; try again after interactive render.
            }
        }
    }

}
