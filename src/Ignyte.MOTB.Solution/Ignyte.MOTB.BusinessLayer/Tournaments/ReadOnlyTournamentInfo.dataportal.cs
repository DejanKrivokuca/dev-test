using System.ComponentModel.DataAnnotations;
using Csla;
using Ignyte.MOTB.DataAccess.Tournaments;
using Ignyte.MOTB.DataAccess.TournamentToTeams;

namespace Ignyte.MOTB.BusinessLayer.Tournaments
{
    public partial class ReadOnlyTournamentInfo
    {
        [FetchChild]
        private void Fetch(TournamentDTO data)
        {
            Key = data.Key;
            Name = data.Name;
            DateTimeStart = data.DateTimeStart;
            DateTimeEnd = data.DateTimeEnd;
            Year = data.Year;
            TSportKey = data.TSportKey;
            TBracketSizeKey = data.TBracketSizeKey;
            MasterTBracketKey = data.MasterTBracketKey;
            MaxEntriesPerPlayer = data.MaxEntriesPerPlayer;
            IsStarted = data.IsStarted;
            IsFinished = data.IsFinished;
            GamesFinishedCount = data.GamesFinishedCount;
            GamesTotalCount = data.GamesTotalCount;
            EntryStartDateTime = data.EntryStartDateTime;
            EntryEndDateTime = data.EntryEndDateTime;
            IsPublished = data.IsPublished;
        }
    }
}
