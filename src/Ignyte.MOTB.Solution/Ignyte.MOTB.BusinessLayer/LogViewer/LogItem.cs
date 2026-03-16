using Csla;

namespace Ignyte.MOTB.BusinessLayer.LogViewer;

[Serializable]
public partial class LogItem : ReadOnlyBase<LogItem>
{
    public static readonly PropertyInfo<int> IdProperty = RegisterProperty<int>(c => c.Id);
    public int Id
    {
        get => GetProperty(IdProperty);
        private set => LoadProperty(IdProperty, value);
    }

    public static readonly PropertyInfo<string> MessageProperty = RegisterProperty<string>(c => c.Message);
    public string Message
    {
        get => GetProperty(MessageProperty);
        private set => LoadProperty(MessageProperty, value);
    }

    public static readonly PropertyInfo<string> LevelProperty = RegisterProperty<string>(c => c.Level);
    public string Level
    {
        get => GetProperty(LevelProperty);
        private set => LoadProperty(LevelProperty, value);
    }

    public static readonly PropertyInfo<DateTime> TimeStampProperty = RegisterProperty<DateTime>(c => c.TimeStamp);
    public DateTime TimeStamp
    {
        get => GetProperty(TimeStampProperty);
        private set => LoadProperty(TimeStampProperty, value);
    }

    public static readonly PropertyInfo<string> ExceptionProperty = RegisterProperty<string>(c => c.Exception);
    public string Exception
    {
        get => GetProperty(ExceptionProperty);
        private set => LoadProperty(ExceptionProperty, value);
    }

    public static readonly PropertyInfo<string> UserIdProperty = RegisterProperty<string>(c => c.UserId);
    public string UserId
    {
        get => GetProperty(UserIdProperty);
        private set => LoadProperty(UserIdProperty, value);
    }
}
