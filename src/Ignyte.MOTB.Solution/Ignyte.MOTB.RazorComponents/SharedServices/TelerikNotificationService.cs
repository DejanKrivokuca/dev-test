using Telerik.Blazor;
using Telerik.Blazor.Components;

namespace Ignyte.MOTB.RazorComponents.SharedServices
{
    // NotificationService.cs
    public class TelerikNotificationService
    {
        public event Action<NotificationModel>? OnNotification;

        private void ShowNotification(string text, string theme = "primary")
        {
            Console.WriteLine("Dosli u notification servis");
            var notification = new NotificationModel
            {
                Text = text,
                ThemeColor = theme
            };
            OnNotification?.Invoke(notification);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="text"></param>
        public void ShowSuccess(string text)
        {
            ShowNotification(text, ThemeConstants.Notification.ThemeColor.Success);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="text"></param>
        public void ShowError(string text)
        {
            ShowNotification(text, ThemeConstants.Notification.ThemeColor.Error);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="text"></param>
        public void ShowInfo(string text)
        {
            ShowNotification(text, ThemeConstants.Notification.ThemeColor.Info);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="text"></param>
        public void ShowWarning(string text)
        {
            ShowNotification(text, ThemeConstants.Notification.ThemeColor.Warning);
        }

    }
}
