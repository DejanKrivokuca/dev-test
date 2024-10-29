using System.ComponentModel.DataAnnotations;
using Csla;
using Ignyte.MOTB.DataAccess.Messages;

namespace Ignyte.MOTB.BusinessLayer.Messages
{
    [Serializable]
    public partial class Message : BusinessBase<Message>
    {
        public static readonly PropertyInfo<Guid> KeyProperty = RegisterProperty<Guid>(c => c.Key);

        public Guid? Key
        {
            get => GetProperty(KeyProperty);
            set => SetProperty(KeyProperty, value);
        }

        public static readonly PropertyInfo<Guid> MessageBoardKeyProperty = RegisterProperty<Guid>(c => c.MessageBoardKey);

        [Required]
        public Guid MessageBoardKey
        {
            get => GetProperty(MessageBoardKeyProperty);
            set => SetProperty(MessageBoardKeyProperty, value);
        }

        public static readonly PropertyInfo<string> GroupNameProperty = RegisterProperty<string>(c => c.GroupName);

        public string GroupName
        {
            get => GetProperty(GroupNameProperty);
            set => SetProperty(GroupNameProperty, value);
        }

        public static readonly PropertyInfo<DateTime> DateTimeSentProperty = RegisterProperty<DateTime>(c => c.DateTimeSent);

        public DateTime DateTimeSent
        {
            get => GetProperty(DateTimeSentProperty);
            set => SetProperty(DateTimeSentProperty, value);
        }

        //public static readonly PropertyInfo<int> NameLengthProperty = RegisterProperty<int>(nameof(NameLength));
        //public int NameLength
        //{
        //    get => GetProperty(NameLengthProperty);
        //    set => SetProperty(NameLengthProperty, value);
        //}

        public static readonly PropertyInfo<string?> MessageProperty = RegisterProperty<string?>(c => c.MessageText);

        [Required]
        public string? MessageText
        {
            get => GetProperty(MessageProperty);
            set => SetProperty(MessageProperty, value);
        }

        //public static readonly PropertyInfo<DateTime?> DateTimeProperty = RegisterProperty<DateTime?>(c => c.DateTime);

        //public DateTime? DateTime
        //{
        //    get => GetProperty(DateTimeProperty);
        //    set => SetProperty(DateTimeProperty, value);
        //}
    }
}
