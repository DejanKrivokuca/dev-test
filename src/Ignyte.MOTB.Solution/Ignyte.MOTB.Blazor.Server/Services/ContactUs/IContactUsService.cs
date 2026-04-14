using System.ComponentModel.DataAnnotations;

namespace Ignyte.MOTB.Blazor.Server.Services.ContactUs
{
    public interface IContactUsService
    {
        Task<EmailResult> SendContactFormEmailAsync(ContactModel contactModelData);
        Task<EmailResult> SendEmailAsync(string to, string subject, string body, string? replyTo = null);
        List<StateOption> GetStates();

        public string GetContactEmail();
    }

    public class EmailResult
    {
        public bool Success { get; set; }
        public string? ErrorMessage { get; set; }

        public static EmailResult CreateSuccess() => new() { Success = true };
        public static EmailResult CreateFailure(string errorMessage) => new() { Success = false, ErrorMessage = errorMessage };
    }

    public class ContactFormData
    {
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Organization { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;
        public string Zip { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
    }

    public class ContactModel
    {
        [Required(ErrorMessage = "Name is required")]
        public string Name { get; set; } = string.Empty;

        public string Organization { get; set; } = string.Empty;

        public string Address { get; set; } = string.Empty;

        public string City { get; set; } = string.Empty;

        public string State { get; set; } = string.Empty;

        public string Zip { get; set; } = string.Empty;

        public string Phone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Message is required")]
        public string Message { get; set; } = string.Empty;

        // Honeypot — must remain empty. Bots auto-fill any input named "website".
        public string Website { get; set; } = string.Empty;
    }

    public class StateOption
    {
        public string Text { get; set; } = string.Empty;
        public string Value { get; set; } = string.Empty;
    }
}
