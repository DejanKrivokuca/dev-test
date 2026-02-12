using Csla;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ignyte.MOTB.BusinessLayer.OfficialTournamentToGameType
{
    [Serializable]
    public partial class OfficialTournamentToGameType : BusinessBase<OfficialTournamentToGameType>
    {
        public static readonly PropertyInfo<Guid?> KeyProperty = RegisterProperty<Guid?>(c => c.Key);
        public Guid? Key
        {
            get => GetProperty(KeyProperty);
            set => SetProperty(KeyProperty, value);
        }

        public static readonly PropertyInfo<Guid> TTournamentKeyProperty = RegisterProperty<Guid>(c => c.TTournamentKey, friendlyName: "Tournament");
        [Required]
        public Guid TTournamentKey
        {
            get => GetProperty(TTournamentKeyProperty);
            set => SetProperty(TTournamentKeyProperty, value);
        }

        public static readonly PropertyInfo<Guid> TGameTypeKeyProperty = RegisterProperty<Guid>(c => c.TGameTypeKey, friendlyName: "Game Type");
        [Required]
        public Guid TGameTypeKey
        {
            get => GetProperty(TGameTypeKeyProperty);
            set => SetProperty(TGameTypeKeyProperty, value);
        }

        public static readonly PropertyInfo<Guid> TMessageBoardProperty = RegisterProperty<Guid>(c => c.TMessageBoard, friendlyName: "Message Board");
        [Required]
        public Guid TMessageBoard
        {
            get => GetProperty(TMessageBoardProperty);
            set => SetProperty(TMessageBoardProperty, value);
        }

        public static readonly PropertyInfo<decimal?> PrizepoolProperty = RegisterProperty<decimal?>(c => c.Prizepool, friendlyName: "Prize Pool");
        public decimal? Prizepool
        {
            get => GetProperty(PrizepoolProperty);
            set => SetProperty(PrizepoolProperty, value);
        }

        public static readonly PropertyInfo<decimal?> FantasySalaryCupProperty = RegisterProperty<decimal?>(c => c.FantasySalaryCup, friendlyName: "Fantasy Salary Cup");
        public decimal? FantasySalaryCup
        {
            get => GetProperty(FantasySalaryCupProperty);
            set => SetProperty(FantasySalaryCupProperty, value);
        }

        public static readonly PropertyInfo<bool> IsPlayableOfficiallyProperty = RegisterProperty<bool>(c => c.IsPlayableOfficially, friendlyName: "Is Playable Officially");
        public bool IsPlayableOfficially
        {
            get => GetProperty(IsPlayableOfficiallyProperty);
            set => SetProperty(IsPlayableOfficiallyProperty, value);
        }

        public static readonly PropertyInfo<bool> IsPlayableByGroupProperty = RegisterProperty<bool>(c => c.IsPlayableByGroup, friendlyName: "Is Playable By Group");
        public bool IsPlayableByGroup
        {
            get => GetProperty(IsPlayableByGroupProperty);
            set => SetProperty(IsPlayableByGroupProperty, value);
        }

        public static readonly PropertyInfo<string?> CreatedByProperty = RegisterProperty<string?>(c => c.CreatedBy, friendlyName: "Created By");
        [Required]
        public string? CreatedBy
        {
            get => GetProperty(CreatedByProperty);
            set => SetProperty(CreatedByProperty, value);
        }

        public static readonly PropertyInfo<string?> LastUpdatedByProperty = RegisterProperty<string?>(c => c.LastUpdatedBy, friendlyName: "Last Updated By");
        public string? LastUpdatedBy
        {
            get => GetProperty(LastUpdatedByProperty);
            set => SetProperty(LastUpdatedByProperty, value);
        }

        public static readonly PropertyInfo<bool> ShowTeamRecordsProperty = RegisterProperty<bool>(c => c.ShowTeamRecords, friendlyName: "ShowTeamRecords");
        public bool ShowTeamRecords
        {
            get => GetProperty(ShowTeamRecordsProperty);
            set => SetProperty(ShowTeamRecordsProperty, value);
        }

        public static readonly PropertyInfo<int> MaxSpinCountProperty = RegisterProperty<int>(c => c.MaxSpinCount, friendlyName: "Max Spin Count");
        public int MaxSpinCount
        {
            get => GetProperty(MaxSpinCountProperty);
            set => SetProperty(MaxSpinCountProperty, value);
        }
    }
}
