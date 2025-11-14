using Ignyte.MOTB.Blazor.Server.Services.ContactUs;

using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace Ignyte.MOTB.Blazor.Server.Components.Pages.Public.ContactUs
{
    public partial class MapView : ComponentBase
    {
        private int Height { get; set; } = 300;
        private readonly string _mapId = $"map_{Guid.NewGuid():N}";
        private IJSObjectReference? _module;
        private bool _initialized;

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (!firstRender) return;

            try
            {
                _module = await JS.InvokeAsync<IJSObjectReference>("import", "./assets/js/map.js");
                await RenderMapAsync();
                _initialized = true;
            }
            catch (Exception ex)
            {
                Logger.LogError("Error initializing map: {ExceptionObject}", ex.Message);
            }
        }

        protected override async Task OnParametersSetAsync()
        {
            if (_initialized && _module is not null)
            {
                await RenderMapAsync();
            }
        }

        private async Task RenderMapAsync()
        {
            if (_module is null) return;

            var mapConfig = MapService.GetMapConfiguration();
            var provider = MapService.GetMapProvider();

            Height = mapConfig.Location!.Height;
            
            var opts = new
            {
                marker = true,
                markerTitle = mapConfig.Location!.MarkerTitle,
                mapId = mapConfig.Google?.MapId,
                disableDefaultUI = mapConfig.Google?.DisableDefaultUI ?? false
            };

            switch (provider)
            {
                case MapProviders.Google:
                    await _module.InvokeVoidAsync("initGoogleMap",
                        _mapId, 
                        mapConfig.Location!.Latitude, 
                        mapConfig.Location!.Longitude, 
                        mapConfig.Location!.Zoom,
                        mapConfig.Google!.ApiKey, 
                        opts);
                    break;
                case MapProviders.Leaflet:
                default:
                    await _module.InvokeVoidAsync("initLeafletMap",
                        _mapId, 
                        mapConfig.Location!.Latitude, 
                        mapConfig.Location!.Longitude, 
                        mapConfig.Location!.Zoom, 
                        opts);

                    break;
            }
        }

        public async ValueTask DisposeAsync()
        {
            if (_module is not null)
                await _module.DisposeAsync();
        }
    }
}
