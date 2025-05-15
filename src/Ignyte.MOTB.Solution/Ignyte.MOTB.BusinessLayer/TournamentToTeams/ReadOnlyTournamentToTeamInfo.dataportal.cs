using Csla;
using Ignyte.MOTB.DataAccess.TournamentToTeams;

namespace Ignyte.MOTB.BusinessLayer.TournamentToTeams;

public partial class ReadOnlyTournamentToTeamInfo
{
    [FetchChild]
    private void Fetch(TournamentToTeamDTO data)
    {
        Key = data.Key;
        TTournamentKey = data.TTournamentKey;
        TTeamKey = data.TTeamKey;
        TeamName = data.TeamName;
        TeamShortName = data.TeamShortName;
        TeamIcon = data.TeamIcon;
        Conference = data.Conference;
        OverallRecord = data.OverallRecord;
        ConferenceRecord = data.ConferenceRecord;
        Seed = data.Seed;
        FantasyValue = data.FantasyValue;
    }
}
