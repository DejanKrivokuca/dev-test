using Telerik.Blazor;
using Telerik.Blazor.Components;

namespace Ignyte.MOTB.Blazor.Client.Services
{
    public static class TelerikNotificationExtensions
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="notificationReference"></param>
        /// <param name="message"></param>
        public static void ShowSuccess(this TelerikNotification? notificationReference, string message)
        {
            if (notificationReference == null) return;

            var model = new NotificationModel()
            {
                Text = message,
                ThemeColor = ThemeConstants.Notification.ThemeColor.Success
            };

            notificationReference.Show(model);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="notificationReference"></param>
        /// <param name="message"></param>
        public static void ShowError(this TelerikNotification? notificationReference, string message)
        {
            if (notificationReference == null) return;

            var model = new NotificationModel()
            {
                Text = message,
                ThemeColor = ThemeConstants.Notification.ThemeColor.Error
            };

            notificationReference.Show(model);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="notificationReference"></param>
        /// <param name="message"></param>
        public static void ShowInfo(this TelerikNotification? notificationReference, string message)
        {
            if (notificationReference == null) return;

            var model = new NotificationModel()
            {
                Text = message,
                ThemeColor = ThemeConstants.Notification.ThemeColor.Info
            };

            notificationReference.Show(model);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="notificationReference"></param>
        /// <param name="message"></param>
        public static void ShowWarning(this TelerikNotification? notificationReference, string message)
        {
            if (notificationReference == null) return;

            var model = new NotificationModel()
            {
                Text = message,
                ThemeColor = ThemeConstants.Notification.ThemeColor.Warning
            };

            notificationReference.Show(model);
        }
    }
}
