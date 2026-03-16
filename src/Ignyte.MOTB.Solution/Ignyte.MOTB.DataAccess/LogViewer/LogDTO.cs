namespace Ignyte.MOTB.DataAccess.LogViewer
{
    public class LogDTO
    {
        public int Id { get; set; }
        public string Message { get; set; } = string.Empty;
        public string? MessageTemplate { get; set; }
        public string Level { get; set; } = string.Empty;
        public DateTime TimeStamp { get; set; }
        public string? Exception { get; set; }
        public string? Properties { get; set; }
        public string? UserId { get; set; }
    }
}
