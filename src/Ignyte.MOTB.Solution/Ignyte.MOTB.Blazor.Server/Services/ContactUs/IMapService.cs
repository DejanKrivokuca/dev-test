namespace Ignyte.MOTB.Blazor.Server.Services.ContactUs
{
    public interface IMapService
    {
        MapConfiguration GetMapConfiguration();
        bool IsGoogleMapsEnabled();
        MapProviders GetMapProvider();
    }

    public class MapConfiguration
    {
        public MapProviders Provider { get; set; } =  MapProviders.Leaflet; // "leaflet" or "google"
        public LocationConfiguration? Location { get; set; }
        public GoogleMapsConfig? Google { get; set; }
    }

    public class GoogleMapsConfig
    {
        public string? ApiKey { get; set; }
        public string? MapId { get; set; }
        public bool DisableDefaultUI { get; set; } = false;
    }

    public class LocationConfiguration
    {
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public int Zoom { get; set; }
        public int Height { get; set; }
        public string MarkerTitle { get; set; } = string.Empty;
    }
}
