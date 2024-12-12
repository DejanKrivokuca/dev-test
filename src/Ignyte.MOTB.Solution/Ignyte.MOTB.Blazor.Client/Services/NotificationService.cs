using Telerik.Blazor.Components;
using Telerik.Blazor;

namespace Ignyte.MOTB.Blazor.Client.Services
{
    public class NotificationService
    {
        public static NotificationModel? GetNotificationModel(string state, string businessObject)
        {
            NotificationModel? model;

            switch (state)
            {
                case NotificationType.Error:
                    model = new NotificationModel()
                    {
                        Text = $"Failed to save {businessObject}",
                        ThemeColor = ThemeConstants.Notification.ThemeColor.Error
                    };
                    break;
                case NotificationType.Success:
                    model = new NotificationModel()
                    {
                        Text = $"Successfully saved {businessObject}",
                        ThemeColor = ThemeConstants.Notification.ThemeColor.Success
                    };
                    break;
                default:
                    model = null;
                    break;
            }

            return model;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="message"></param>
        /// <returns></returns>
        public static NotificationModel? GetSuccessNotificationModel(string message)
        {
            NotificationModel? model;

            model = new NotificationModel()
            {
                Text = message,
                ThemeColor = ThemeConstants.Notification.ThemeColor.Success
            };

            return model;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="message"></param>
        /// <returns></returns>
        public static NotificationModel? GetErrorNotificationModel(string message)
        {
            NotificationModel? model;

            model = new NotificationModel()
            {
                Text = message,
                ThemeColor = ThemeConstants.Notification.ThemeColor.Error
            };

            return model;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="message"></param>
        /// <returns></returns>
        public static NotificationModel? GetInfoNotificationModel(string message)
        {
            NotificationModel? model;

            model = new NotificationModel()
            {
                Text = message,
                ThemeColor = ThemeConstants.Notification.ThemeColor.Info
            };

            return model;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="message"></param>
        /// <returns></returns>
        public static NotificationModel? GetWarningNotificationModel(string message)
        {
            NotificationModel? model;

            model = new NotificationModel()
            {
                Text = message,
                ThemeColor = ThemeConstants.Notification.ThemeColor.Warning
            };

            return model;
        }

        public static class NotificationType
        {
            public const string Success = "success";
            public const string Info = "info";
            public const string Warning = "warning";
            public const string Error = "error";
        }
    }
}
