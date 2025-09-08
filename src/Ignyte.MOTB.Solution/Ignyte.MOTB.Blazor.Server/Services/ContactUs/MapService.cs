namespace Ignyte.MOTB.Blazor.Server.Services.ContactUs
{
    public class MapService : IMapService
    {
        private readonly IConfiguration _configuration;
        private readonly MapConfiguration _mapConfig;

        public MapService(IConfiguration configuration)
        {
            _configuration = configuration;
            _mapConfig = new MapConfiguration();
            _configuration.GetSection("Map").Bind(_mapConfig);
        }

        public MapConfiguration GetMapConfiguration()
        {
            return _mapConfig;
        }

        public bool IsGoogleMapsEnabled()
        {
            return _mapConfig.Provider.Equals(MapProviders.Google)
                   && !string.IsNullOrWhiteSpace(_mapConfig.Google?.ApiKey);
        }

        public MapProviders GetMapProvider()
        {
            return IsGoogleMapsEnabled() ? MapProviders.Google : MapProviders.Leaflet;
        }
    }
}
