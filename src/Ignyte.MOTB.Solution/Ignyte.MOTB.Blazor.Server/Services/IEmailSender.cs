using Ignyte.MOTB.Blazor.Client.Services;
using Ignyte.MOTB.RazorComponents.SharedClasses;

namespace Ignyte.MOTB.Blazor.Server.Services
{
    public interface IEmailSender
    {
        Task SendEmailWithTemplateAsync(string email, string subject, EmailData emailData);
        Task SendResetEmailWithTemplateAsync(string email, string subject, EmailData emailData);
        Task SendJoinGroupEmailWithTemplateAsync(string email, string subject, EmailData emailData);
        Task SendAccountAndGroupJoinEmailAsync(string email, string subject, EmailData emailData);
        Task SendEmailAsync(string email, string subject, string htmlMessage);
    }
}
