using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Ignyte.MOTB.RazorComponents.Services
{
    public class ToastMessage
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string? Title { get; set; }
        public string? Message { get; set; }
        public ToastType Type { get; set; }
        public int Duration { get; set; } // In milliseconds
        public bool IsClosing { get; set; } = false; 
        public bool IsVisible { get; set; } = false;
    }

    public enum ToastType
    {
        Success,
        Error,
        Warning,
        Info
    }

    public enum ToastPosition
    {
        TopLeft,
        TopRight,
        BottomLeft,
        BottomRight
    }

    public class ToastService
    {
        // Event to show toast message
        public event Action<ToastMessage>? OnShow;

        /// <summary>
        /// Method to show toast message
        /// </summary>
        /// <param name="message"></param>
        /// <param name="type"></param>
        /// <param name="title"></param>
        /// <param name="duration"></param>
        public void ShowToast(string message, ToastType type, string? title = null, int? duration = null)
        {
            var toast = new ToastMessage
            {
                Message = message,
                Type = type,
                Title = title,
                Duration = duration ?? 5000 // Default duration is 5 seconds
            };

            OnShow?.Invoke(toast);
        }
    }
}
