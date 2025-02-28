using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ignyte.MOTB.RazorComponents.TournamentBracket.BracketData.VersionTwo
{
    public class Team
    {
        public Guid Key { get; set; }
        public string Name { get; set; }
        public string ShortName { get; set; }
        public int Seed { get; set; }
        public string Icon { get; set; }
        public string OverallRecord { get; set; }
        public string ConferenceRecord { get; set; }

        public Team()
        {
            Name = string.Empty;
            ShortName = string.Empty;
            Icon = string.Empty;
            OverallRecord = string.Empty;
            ConferenceRecord = string.Empty;
        }
    }
}
