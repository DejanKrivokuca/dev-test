using Csla;
using Ignyte.MOTB.BusinessLayer.Games;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ignyte.MOTB.BusinessLayer.Entries
{
    [Serializable]
    public partial class EntryAction : BusinessBase<EntryAction>
    {
        public static readonly PropertyInfo<Guid> TIdentityUserIdProperty = RegisterProperty<Guid>(c => c.TIdentityUserId);

        [Required]
        public Guid TIdentityUserId
        {
            get => GetProperty(TIdentityUserIdProperty);
            set => SetProperty(TIdentityUserIdProperty, value);
        }

        public static readonly PropertyInfo<Guid> TOfficialTournamentToGameTypeKeyProperty = RegisterProperty<Guid>(c => c.TOfficialTournamentToGameTypeKey);

        [Required]
        public Guid TOfficialTournamentToGameTypeKey
        {
            get => GetProperty(TOfficialTournamentToGameTypeKeyProperty);
            set => SetProperty(TOfficialTournamentToGameTypeKeyProperty, value);
        }

        public static readonly PropertyInfo<Guid> TGroupToTournamentKeyProperty = RegisterProperty<Guid>(c => c.TGroupToTournamentKey);

        [Required]
        public Guid TGroupToTournamentKey
        {
            get => GetProperty(TGroupToTournamentKeyProperty);
            set => SetProperty(TGroupToTournamentKeyProperty, value);
        }

        public static readonly PropertyInfo<string> ActionNameProperty = RegisterProperty<string>(c => c.ActionName);

        [Required]
        public string ActionName
        {
            get => GetProperty(ActionNameProperty);
            set => SetProperty(ActionNameProperty, value);
        }

        public static readonly PropertyInfo<bool> IsAllowedProperty = RegisterProperty<bool>(c => c.IsAllowed);

        [Required]
        public bool IsAllowed
        {
            get => GetProperty(IsAllowedProperty);
            set => SetProperty(IsAllowedProperty, value);
        }

        public static readonly PropertyInfo<int> CreatedEntriesForUserProperty = RegisterProperty<int>(c => c.CreatedEntriesForUser);
        public int CreatedEntriesForUser
        {
            get => GetProperty(CreatedEntriesForUserProperty);
            set => SetProperty(CreatedEntriesForUserProperty, value);
        }

        public static readonly PropertyInfo<int> TotalCreatedEntriesForUserProperty = RegisterProperty<int>(c => c.TotalCreatedEntriesForUser);
        public int TotalCreatedEntriesForUser
        {
            get => GetProperty(TotalCreatedEntriesForUserProperty);
            set => SetProperty(TotalCreatedEntriesForUserProperty, value);
        }
    }
}
