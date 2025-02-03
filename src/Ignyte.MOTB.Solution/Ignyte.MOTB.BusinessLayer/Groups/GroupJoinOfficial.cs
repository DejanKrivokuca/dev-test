using Csla;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ignyte.MOTB.BusinessLayer.Groups
{
    [Serializable]
    public partial class GroupJoinOfficial : BusinessBase<GroupJoinOfficial>
    {
        public static readonly PropertyInfo<Guid> GroupKeyProperty = RegisterProperty<Guid>(c => c.GroupKey);

        public Guid GroupKey
        {
            get => GetProperty(GroupKeyProperty);
            set => SetProperty(GroupKeyProperty, value);
        }

        public static readonly PropertyInfo<string> TournamentNameProperty = RegisterProperty<string>(c => c.TournamentName);

        public string TournamentName
        {
            get => GetProperty(TournamentNameProperty);
            set => SetProperty(TournamentNameProperty, value);
        }
    }
}
