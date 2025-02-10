using Telerik.Blazor;
using Telerik.Blazor.Components;

namespace Ignyte.MOTB.Blazor.Client.Services
{
    public static class TelerikNotificationExtensions
    {
        private static void ShowNotification(this TelerikNotification? notificationReference, string message, string themeColor)
        {
            if (notificationReference == null) return;

            var model = new NotificationModel()
            {
                Text = message,
                ThemeColor = themeColor
            };

            notificationReference.Show(model);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="notificationReference"></param>
        /// <param name="message"></param>
        public static void ShowSuccess(this TelerikNotification? notificationReference, string message)
        {
            notificationReference.ShowNotification(message, ThemeConstants.Notification.ThemeColor.Success);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="notificationReference"></param>
        /// <param name="message"></param>
        public static void ShowError(this TelerikNotification? notificationReference, string message)
        {
            notificationReference.ShowNotification(message, ThemeConstants.Notification.ThemeColor.Error);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="notificationReference"></param>
        /// <param name="message"></param>
        public static void ShowInfo(this TelerikNotification? notificationReference, string message)
        {
            notificationReference.ShowNotification(message, ThemeConstants.Notification.ThemeColor.Info);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="notificationReference"></param>
        /// <param name="message"></param>
        public static void ShowWarning(this TelerikNotification? notificationReference, string message)
        {
            notificationReference.ShowNotification(message, ThemeConstants.Notification.ThemeColor.Warning);
        }
    }
}
