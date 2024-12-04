using Ignyte.MOTB.Blazor.Server.EmailTemplates;

namespace Ignyte.MOTB.Blazor.Server.Services
{
    public interface IEmailSender
    {
        Task SendEmailWithTemplateAsync(string email, string subject, EmailData emailData);
        Task SendResetEmailWithTemplateAsync(string email, string subject, EmailData emailData);
        Task SendEmailAsync(string email, string subject, string htmlMessage);
    }
}
