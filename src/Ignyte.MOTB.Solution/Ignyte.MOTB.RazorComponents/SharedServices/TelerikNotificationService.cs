using Ignyte.MOTB.RazorComponents.SharedClasses;
using Telerik.Blazor;
using Telerik.Blazor.Components;

namespace Ignyte.MOTB.RazorComponents.SharedServices
{
    // NotificationService.cs
    public class TelerikNotificationService
    {
        public event Action<NotificationModel>? OnNotification;
        public event Action<NotificationModel>? OnNotificationForServer;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="text"></param>
        /// <param name="notificationTarget"></param>
        /// <param name="notificationTheme"></param>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        private void ShowNotification(string text, NotificationTarget notificationTarget, string notificationTheme = ThemeConstants.Notification.ThemeColor.Primary)
        {
            var notification = new NotificationModel
            {
                Text = text,
                ThemeColor = notificationTheme
            };

            switch (notificationTarget)
            {
                case NotificationTarget.Auto:
                    OnNotification?.Invoke(notification);
                    break;
                case NotificationTarget.Server:
                    OnNotificationForServer?.Invoke(notification);
                    break;

                case NotificationTarget.WASM:
                    break;

                case NotificationTarget.Static:
                    break;

                default:
                    throw new ArgumentOutOfRangeException(nameof(notificationTarget), notificationTarget, null);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="text"></param>
        /// <param name="notificationTarget"></param>
        public void ShowSuccess(string text, NotificationTarget notificationTarget = NotificationTarget.Auto)
        {
            ShowNotification(text, notificationTarget, ThemeConstants.Notification.ThemeColor.Success);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="text"></param>
        /// <param name="notificationTarget"></param>
        public void ShowError(string text, NotificationTarget notificationTarget = NotificationTarget.Auto)
        {
            ShowNotification(text, notificationTarget, ThemeConstants.Notification.ThemeColor.Error);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="text"></param>
        /// <param name="notificationTarget"></param>
        public void ShowInfo(string text, NotificationTarget notificationTarget = NotificationTarget.Auto)
        {
            ShowNotification(text, notificationTarget, ThemeConstants.Notification.ThemeColor.Info);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="text"></param>
        /// <param name="notificationTarget"></param>
        public void ShowWarning(string text, NotificationTarget notificationTarget = NotificationTarget.Auto)
        {
            ShowNotification(text, notificationTarget, ThemeConstants.Notification.ThemeColor.Warning);
        }
    }
}
