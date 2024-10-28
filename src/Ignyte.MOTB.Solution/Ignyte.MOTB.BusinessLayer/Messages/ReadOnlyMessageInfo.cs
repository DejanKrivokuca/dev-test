using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography.X509Certificates;
using Csla;
using Ignyte.MOTB.DataAccess.Messages;

namespace Ignyte.MOTB.BusinessLayer.Messages
{
    [Serializable]
    public partial class ReadOnlyMessageInfo : ReadOnlyBase<ReadOnlyMessageInfo>
    {
        public static readonly PropertyInfo<Guid> KeyProperty = RegisterProperty<Guid>(c => c.Key);

        public Guid? Key
        {
            get => GetProperty(KeyProperty);
            private set => LoadProperty(KeyProperty, value);
        }

        public static readonly PropertyInfo<string> GroupNameProperty = RegisterProperty<string>(c => c.GroupName);

        public string GroupName
        {
            get => GetProperty(GroupNameProperty);
            private set => LoadProperty(GroupNameProperty, value);
        }

        public static readonly PropertyInfo<string?> MessageTextProperty = RegisterProperty<string?>(c => c.MessageText);

        public string? MessageText
        {
            get => GetProperty(MessageTextProperty);
            private set => LoadProperty(MessageTextProperty, value);
        }

        public static readonly PropertyInfo<DateTime> DateCreatedProperty = RegisterProperty<DateTime>(c => c.DateCreated);

        public DateTime DateCreated
        {
            get => GetProperty(DateCreatedProperty);
            private set => LoadProperty(DateCreatedProperty, value);
        }

        //public static readonly PropertyInfo<DateTime> DateTimeProperty = RegisterProperty<DateTime>(c => c.DateTime);

        //public DateTime? DateTime
        //{
        //    get => GetProperty(DateTimeProperty);
        //    private set => LoadProperty(DateTimeProperty, value);
        //}
    }
}
