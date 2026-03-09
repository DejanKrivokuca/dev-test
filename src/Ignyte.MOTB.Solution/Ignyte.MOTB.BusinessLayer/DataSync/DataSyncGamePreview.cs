using Csla;

namespace Ignyte.MOTB.BusinessLayer.DataSync;

[Serializable]
public partial class DataSyncGamePreview : ReadOnlyBase<DataSyncGamePreview>
{
    public static readonly PropertyInfo<string> TournamentNameProperty = RegisterProperty<string>(c => c.TournamentName);
    public string TournamentName
    {
        get => GetProperty(TournamentNameProperty);
        private set => LoadProperty(TournamentNameProperty, value);
    }

    public static readonly PropertyInfo<string> SourceHomeTeamProperty = RegisterProperty<string>(c => c.SourceHomeTeam);
    public string SourceHomeTeam
    {
        get => GetProperty(SourceHomeTeamProperty);
        private set => LoadProperty(SourceHomeTeamProperty, value);
    }

    public static readonly PropertyInfo<string> SourceAwayTeamProperty = RegisterProperty<string>(c => c.SourceAwayTeam);
    public string SourceAwayTeam
    {
        get => GetProperty(SourceAwayTeamProperty);
        private set => LoadProperty(SourceAwayTeamProperty, value);
    }

    public static readonly PropertyInfo<int?> SourceHomeScoreProperty = RegisterProperty<int?>(c => c.SourceHomeScore);
    public int? SourceHomeScore
    {
        get => GetProperty(SourceHomeScoreProperty);
        private set => LoadProperty(SourceHomeScoreProperty, value);
    }

    public static readonly PropertyInfo<int?> SourceAwayScoreProperty = RegisterProperty<int?>(c => c.SourceAwayScore);
    public int? SourceAwayScore
    {
        get => GetProperty(SourceAwayScoreProperty);
        private set => LoadProperty(SourceAwayScoreProperty, value);
    }

    public static readonly PropertyInfo<string> SourceEspnGameIdProperty = RegisterProperty<string>(c => c.SourceEspnGameId);
    public string SourceEspnGameId
    {
        get => GetProperty(SourceEspnGameIdProperty);
        private set => LoadProperty(SourceEspnGameIdProperty, value);
    }

    public static readonly PropertyInfo<DateTime?> SourceDateProperty = RegisterProperty<DateTime?>(c => c.SourceDate);
    public DateTime? SourceDate
    {
        get => GetProperty(SourceDateProperty);
        private set => LoadProperty(SourceDateProperty, value);
    }

    public static readonly PropertyInfo<int?> MotbRoundNumberProperty = RegisterProperty<int?>(c => c.MotbRoundNumber);
    public int? MotbRoundNumber
    {
        get => GetProperty(MotbRoundNumberProperty);
        private set => LoadProperty(MotbRoundNumberProperty, value);
    }

    public static readonly PropertyInfo<int?> MotbGameNumberProperty = RegisterProperty<int?>(c => c.MotbGameNumber);
    public int? MotbGameNumber
    {
        get => GetProperty(MotbGameNumberProperty);
        private set => LoadProperty(MotbGameNumberProperty, value);
    }

    public static readonly PropertyInfo<string> MotbTeam1Property = RegisterProperty<string>(c => c.MotbTeam1);
    public string MotbTeam1
    {
        get => GetProperty(MotbTeam1Property);
        private set => LoadProperty(MotbTeam1Property, value);
    }

    public static readonly PropertyInfo<string> MotbTeam2Property = RegisterProperty<string>(c => c.MotbTeam2);
    public string MotbTeam2
    {
        get => GetProperty(MotbTeam2Property);
        private set => LoadProperty(MotbTeam2Property, value);
    }

    public static readonly PropertyInfo<int?> MotbTeam1ScoreProperty = RegisterProperty<int?>(c => c.MotbTeam1Score);
    public int? MotbTeam1Score
    {
        get => GetProperty(MotbTeam1ScoreProperty);
        private set => LoadProperty(MotbTeam1ScoreProperty, value);
    }

    public static readonly PropertyInfo<int?> MotbTeam2ScoreProperty = RegisterProperty<int?>(c => c.MotbTeam2Score);
    public int? MotbTeam2Score
    {
        get => GetProperty(MotbTeam2ScoreProperty);
        private set => LoadProperty(MotbTeam2ScoreProperty, value);
    }

    public static readonly PropertyInfo<string> MotbWinnerProperty = RegisterProperty<string>(c => c.MotbWinner);
    public string MotbWinner
    {
        get => GetProperty(MotbWinnerProperty);
        private set => LoadProperty(MotbWinnerProperty, value);
    }

    public static readonly PropertyInfo<string> SyncStatusProperty = RegisterProperty<string>(c => c.SyncStatus);
    public string SyncStatus
    {
        get => GetProperty(SyncStatusProperty);
        private set => LoadProperty(SyncStatusProperty, value);
    }
}
