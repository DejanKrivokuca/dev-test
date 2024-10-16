namespace Ignyte.MOTB.DataAccess.Models
{
    public class Tournament
    {
        public required string Name { get; set; }
        public DateTime StartTime { get; set; }
        public int TeamsCount { get; set; }
        public required string Status { get; set; }
    }

}
