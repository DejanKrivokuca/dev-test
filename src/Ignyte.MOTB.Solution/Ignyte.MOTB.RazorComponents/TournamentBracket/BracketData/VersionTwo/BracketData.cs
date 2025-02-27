using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ignyte.MOTB.RazorComponents.TournamentBracket.BracketData.VersionTwo
{
    public class BracketData
    {
        public int BracketSize { get; set; }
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
