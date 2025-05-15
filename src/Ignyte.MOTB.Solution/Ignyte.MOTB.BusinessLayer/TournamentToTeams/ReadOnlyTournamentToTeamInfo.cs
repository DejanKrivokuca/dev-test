using System.ComponentModel.DataAnnotations;
using Csla;

namespace Ignyte.MOTB.BusinessLayer.TournamentToTeams
{
    [Serializable]
    public partial class ReadOnlyTournamentToTeamInfo : ReadOnlyBase<ReadOnlyTournamentToTeamInfo>
    {
        public static readonly PropertyInfo<Guid> KeyProperty = RegisterProperty<Guid>(c => c.Key);

        public Guid? Key
        {
            get => GetProperty(KeyProperty);
            private set => LoadProperty(KeyProperty, value);
        }

        public static readonly PropertyInfo<Guid> TTournamentKeyProperty = RegisterProperty<Guid>(c => c.TTournamentKey);
        [Required]
        public Guid TTournamentKey
        {
            get => GetProperty(TTournamentKeyProperty);
            private set => LoadProperty(TTournamentKeyProperty, value);
        }

        public static readonly PropertyInfo<Guid> TTeamKeyProperty = RegisterProperty<Guid>(c => c.TTeamKey);
        [Required]
        public Guid TTeamKey
        {
            get => GetProperty(TTeamKeyProperty);
            private set => LoadProperty(TTeamKeyProperty, value);
        }

        public static readonly PropertyInfo<string> TeamNameProperty = RegisterProperty<string>(c => c.TeamName, "Team name");
        public string TeamName
        {
            get => GetProperty(TeamNameProperty);
            private set => LoadProperty(TeamNameProperty, value);
        }

        public static readonly PropertyInfo<string> TeamShortNameProperty = RegisterProperty<string>(c => c.TeamShortName, friendlyName:"Short team name");
        public string TeamShortName
        {
            get => GetProperty(TeamShortNameProperty);
            private set => LoadProperty(TeamShortNameProperty, value);
        }

        public static readonly PropertyInfo<string?> TeamIconProperty = RegisterProperty<string?>(c => c.TeamIcon, friendlyName: "Team icon");

        public string? TeamIcon
        {
            get => GetProperty(TeamIconProperty);
            private set => LoadProperty(TeamIconProperty, value);
        }

        public static readonly PropertyInfo<string> ConferenceProperty = RegisterProperty<string>(c => c.Conference);
        [Required]
        public string Conference
        {
            get => GetProperty(ConferenceProperty);
            private set => LoadProperty(ConferenceProperty, value);
        }

        public static readonly PropertyInfo<string> OverallRecordProperty = RegisterProperty<string>(c => c.OverallRecord);
        [Required]
        public string OverallRecord
        {
            get => GetProperty(OverallRecordProperty);
            private set => LoadProperty(OverallRecordProperty, value);
        }

        public static readonly PropertyInfo<string> ConferenceRecordProperty = RegisterProperty<string>(c => c.ConferenceRecord);
        [Required]
        public string ConferenceRecord
        {
            get => GetProperty(ConferenceRecordProperty);
            private set => LoadProperty(ConferenceRecordProperty, value);
        }

        public static readonly PropertyInfo<int> SeedProperty = RegisterProperty<int>(c => c.Seed);
        [Required]
        public int Seed
        {
            get => GetProperty(SeedProperty);
            private set => LoadProperty(SeedProperty, value);
        }

        public static readonly PropertyInfo<int> FantasyValueProperty = RegisterProperty<int>(c => c.FantasyValue);
        [Required]
        public int FantasyValue
        {
            get => GetProperty(FantasyValueProperty);
            private set => LoadProperty(FantasyValueProperty, value);
        }
    }
}

