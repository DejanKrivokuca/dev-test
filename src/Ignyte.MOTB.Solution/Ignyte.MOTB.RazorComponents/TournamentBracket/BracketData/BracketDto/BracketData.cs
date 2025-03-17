namespace Ignyte.MOTB.RazorComponents.TournamentBracket.BracketData.BracketDto
{
    public class BracketData
    {
        public BracketTypeEnum BracketType { get; set; }
        public Guid BracketKey { get; set; }
        public List<Team> Teams { get; set; }
        public List<Game> Games { get; set; }

        public BracketData()
        {
            Teams = new List<Team>();
            Games = new List<Game>();
        }
    }
}
