namespace Ignyte.MOTB.RazorComponents.SharedClasses
{
    public class EmailRequest(string email, string subject, EmailData emailData)
    {
        public string Email { get; set; } = email;
        public string Subject { get; set; } = subject;
        public EmailData EmailData { get; set; } = emailData;
    }
}
