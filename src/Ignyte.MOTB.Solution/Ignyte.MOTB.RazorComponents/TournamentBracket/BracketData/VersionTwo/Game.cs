using Ignyte.TournamentBracket;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace Ignyte.MOTB.RazorComponents.TournamentBracket.BracketData.VersionTwo
{
    public class Game : IGameData
    {
        public Guid Key { get; set; }
        public Guid? Team1TTeamKey { get; set; }
        public Guid? Team2TTeamKey { get; set; }
        public Guid? Team1PreviousTGameKey { get; set; }
        public Guid? Team2PreviousTGameKey { get; set; }
        public Guid? WinnerTTeamKey { get; set; }
        public int? Team1Score { get; set; }
        public int? Team2Score { get; set; }
        public int RoundNumber { get; set; }
        public int GameNumber { get; set; }

        private int _winnerIndex;
        public int WinnerIndex
        {
            get
            {
                _winnerIndex = GetWinnerIndex();
                return _winnerIndex;
            }
            set
            {
                _winnerIndex = value;
                SetWinner(_winnerIndex);
            }
        }

        private int GetWinnerIndex()
        {
            return WinnerTTeamKey == null ? -1 : WinnerTTeamKey == Team1TTeamKey ? 0 : WinnerTTeamKey == Team2TTeamKey ? 1 : throw new Exception("Imposible team winner key");
        }

        private void SetWinner(int index)
        {
            switch (index)
            {
                case 0:
                    WinnerTTeamKey = Team1TTeamKey;
                    break;
                case 1:
                    WinnerTTeamKey = Team2TTeamKey;
                    break;
                default:
                    WinnerTTeamKey = null;
                    break;
            }

        }

        private int?[] _score = new int?[2];
        public int?[] Score
        {
            get
            {
                _score[0] = Team1Score;
                _score[1] = Team2Score;
                return _score;
            }
            set
            {
                _score = value;
                Team1Score = _score[0];
                Team2Score = _score[1];
            }
        }
    }
}
