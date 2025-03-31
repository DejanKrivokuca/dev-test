using Ignyte.MOTB.DataAccess.SharedModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ignyte.MOTB.DataAccess.Games
{
    public class GameDTO : BaseDTO
    {
        public Guid? Key { get; set; }

        public Guid TBracketKey { get; set; }

        public Guid? Team1TTeamKey { get; set; }

        public Guid? Team1PreviousTGameKey { get; set; }

        public Guid? Team2TTeamKey { get; set; }

        public Guid? Team2PreviousTGameKey { get; set; }

        public Guid? WinnerTTeamKey { get; set; }

        public int? Team1Score { get; set; }

        public int? Team2Score { set; get; }

        public DateTime DateTimeStart { get; set; }
        public DateTime? DateLastUpdated { get; set; }

        public int RoundNumber { get; set; }

        public int GameNumber { get; set; }

        public string? Team1Name { get; set; }
        public string? Team2Name { get; set; }
    }
}
