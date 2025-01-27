using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography.X509Certificates;
using Csla;
using Ignyte.MOTB.DataAccess.GroupLeaderboards;

namespace Ignyte.MOTB.BusinessLayer.GroupLeaderboards
{
    [Serializable]
    public partial class ReadOnlyGroupLeaderboardInfo : ReadOnlyBase<ReadOnlyGroupLeaderboardInfo>
    {
        public static readonly PropertyInfo<Guid> KeyProperty = RegisterProperty<Guid>(c => c.Key);

        public Guid? Key
        {
            get => GetProperty(KeyProperty);
            private set => LoadProperty(KeyProperty, value);
        }

        public static readonly PropertyInfo<string> NameProperty = RegisterProperty<string>(c => c.Name);

        public string Name
        {
            get => GetProperty(NameProperty);
            private set => LoadProperty(NameProperty, value);
        }

        public static readonly PropertyInfo<bool> IsPublicProperty = RegisterProperty<bool>(c => c.IsPublic);

        public bool? IsPublic
        {
            get => GetProperty(IsPublicProperty);
            private set => LoadProperty(IsPublicProperty, value);
        }
    }
}
