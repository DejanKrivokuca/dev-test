using System.ComponentModel.DataAnnotations;
using Csla;
using Ignyte.MOTB.DataAccess;
using Ignyte.MOTB.DataAccess.TournamentToTeams;
using Microsoft.Extensions.Logging;

namespace Ignyte.MOTB.BusinessLayer.TournamentToTeams
{
    [Serializable]
    public partial class TournamentToTeam() : BusinessBase<TournamentToTeam>, IPickableTeam
    {
        public static readonly PropertyInfo<Guid> KeyProperty = RegisterProperty<Guid>(c => c.Key);

        public Guid? Key
        {
            get => GetProperty(KeyProperty);
            set => SetProperty(KeyProperty, value);
        }

        public static readonly PropertyInfo<Guid> TTournamentKeyProperty = RegisterProperty<Guid>(c => c.TTournamentKey);
        [Required]
        public Guid TTournamentKey
        {
            get => GetProperty(TTournamentKeyProperty);
            set => SetProperty(TTournamentKeyProperty, value);
        }

        public static readonly PropertyInfo<Guid> TTeamKeyProperty = RegisterProperty<Guid>(c => c.TTeamKey);
        [Required]
        public Guid TTeamKey
        {
            get => GetProperty(TTeamKeyProperty);
            set => SetProperty(TTeamKeyProperty, value);
        }

        public static readonly PropertyInfo<string> TeamNameProperty = RegisterProperty<string>(c => c.TeamName, friendlyName:"Team name");

        public string TeamName
        {
            get => GetProperty(TeamNameProperty);
            set => SetProperty(TeamNameProperty, value);
        }

        public static readonly PropertyInfo<string> TeamShortNameProperty = RegisterProperty<string>(c => c.TeamShortName, friendlyName: "Short team name");

        public string TeamShortName
        {
            get => GetProperty(TeamShortNameProperty);
            set => SetProperty(TeamShortNameProperty, value);
        }


        public static readonly PropertyInfo<string?> TeamIconProperty = RegisterProperty<string?>(c => c.TeamIcon, friendlyName: "Team icon");

        public string? TeamIcon
        {
            get => GetProperty(TeamIconProperty);
            set => SetProperty(TeamIconProperty, value);
        }

        public static readonly PropertyInfo<string> ConferenceProperty = RegisterProperty<string>(c => c.Conference);
        [Required]
        public string Conference
        {
            get => GetProperty(ConferenceProperty);
            set => SetProperty(ConferenceProperty, value);
        }

        public static readonly PropertyInfo<string> OverallRecordProperty = RegisterProperty<string>(c => c.OverallRecord, friendlyName: "Overall record");
        public string OverallRecord
        {
            get => GetProperty(OverallRecordProperty);
            set => SetProperty(OverallRecordProperty, value);
        }

        public static readonly PropertyInfo<string> ConferenceRecordProperty = RegisterProperty<string>(c => c.ConferenceRecord, friendlyName:"Conference record");
        public string ConferenceRecord
        {
            get => GetProperty(ConferenceRecordProperty);
            set => SetProperty(ConferenceRecordProperty, value);
        }

        public static readonly PropertyInfo<int> SeedProperty = RegisterProperty<int>(c => c.Seed);
        [Required]
        public int Seed
        {
            get => GetProperty(SeedProperty);
            set => SetProperty(SeedProperty, value);
        }

        public static readonly PropertyInfo<int> FantasyValueProperty = RegisterProperty<int>(c => c.FantasyValue);
        [Required]
        public int FantasyValue
        {
            get => GetProperty(FantasyValueProperty);
            set => SetProperty(FantasyValueProperty, value);
        }

        public static readonly PropertyInfo<string> CreatedByProperty = RegisterProperty<string>(c => c.CreatedBy, friendlyName: "Created by");
        [StringLength(50, ErrorMessage = "CreatedBy must not exceed 50 characters.")]
        public string CreatedBy
        {
            get => GetProperty(CreatedByProperty);
            set => SetProperty(CreatedByProperty, value);
        }

        public static readonly PropertyInfo<string?> LastUpdatedByProperty =
            RegisterProperty<string?>(c => c.LastUpdatedBy, friendlyName: "Last updated by");
        [StringLength(50, ErrorMessage = "LastUpdatedBy must not exceed 50 characters.")]
        public string? LastUpdatedBy
        {
            get => GetProperty(LastUpdatedByProperty);
            set => SetProperty(LastUpdatedByProperty, value);
        }

        [Create, RunLocal]
        private void Create()
        {
            BusinessRules.CheckRules();
            Key = Guid.Empty;
            base.Child_Create();
        }

        [Create, RunLocal]
        private void CreateWithValues(TournamentToTeamDTO data)
        {
            Key = data.Key;
            TTournamentKey = data.TTournamentKey;
            TTeamKey = data.TTeamKey;
            TeamName = data.TeamName;
            TeamShortName = data.TeamShortName;
            Conference = data.Conference;
            OverallRecord = data.OverallRecord;
            ConferenceRecord = data.ConferenceRecord;
            Seed = data.Seed;
            FantasyValue = data.FantasyValue;
        }

    }
}

