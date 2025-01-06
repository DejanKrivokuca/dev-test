using Csla;
using System.ComponentModel.DataAnnotations;

namespace Ignyte.MOTB.BusinessLayer.FantasyDraftedTeams
{
    [Serializable]
    public partial class FantasyDraftedTeam : BusinessBase<FantasyDraftedTeam>
    {
        public static readonly PropertyInfo<Guid?> KeyProperty = RegisterProperty<Guid?>(c => c.Key);
        public Guid? Key
        {
            get => GetProperty(KeyProperty);
            set => SetProperty(KeyProperty, value);
        }

        public static readonly PropertyInfo<Guid> FantasyEntryKeyProperty = RegisterProperty<Guid>(c => c.FantasyEntryKey);
        [Required]
        public Guid FantasyEntryKey
        {
            get => GetProperty(FantasyEntryKeyProperty);
            set => SetProperty(FantasyEntryKeyProperty, value);
        }

        public static readonly PropertyInfo<Guid> TeamKeyProperty = RegisterProperty<Guid>(c => c.TeamKey);
        [Required]
        public Guid TeamKey
        {
            get => GetProperty(TeamKeyProperty);
            set => SetProperty(TeamKeyProperty, value);
        }

        public static readonly PropertyInfo<DateTime> DateCreatedProperty = RegisterProperty<DateTime>(c => c.DateCreated);
        public DateTime DateCreated
        {
            get => GetProperty(DateCreatedProperty);
            set => SetProperty(DateCreatedProperty, value);
        }

        public static readonly PropertyInfo<string> CreatedByProperty = RegisterProperty<string>(c => c.CreatedBy);
        [Required]
        [StringLength(50, ErrorMessage = "CreatedBy must not exceed 50 characters.")]
        public string CreatedBy
        {
            get => GetProperty(CreatedByProperty);
            set => SetProperty(CreatedByProperty, value);
        }

        public static readonly PropertyInfo<string?> LastUpdatedByProperty = RegisterProperty<string?>(c => c.LastUpdatedBy);
        [StringLength(50, ErrorMessage = "LastUpdatedBy must not exceed 50 characters.")]
        public string? LastUpdatedBy
        {
            get => GetProperty(LastUpdatedByProperty);
            set => SetProperty(LastUpdatedByProperty, value);
        }
    }
}
