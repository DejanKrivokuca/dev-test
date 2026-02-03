using Ignyte.MOTB.RazorComponents.SharedClasses;
using SendGrid;
using SendGrid.Helpers.Mail;

namespace Ignyte.MOTB.Blazor.Server.Services
{
    public class SendGridEmailSender : IEmailSender
    {
        private readonly IConfiguration _configuration;

        public SendGridEmailSender(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public Task SendResetEmailWithTemplateAsync(string email, string subject, EmailData emailData)
        {
            throw new NotImplementedException();
        }


        public Task SendAccountAndGroupJoinEmailAsync(string email, string subject, EmailData emailData)
        {
            throw new NotImplementedException();
        }

        public Task SendJoinGroupEmailWithTemplateAsync(string email, string subject, EmailData emailData)
        {
            throw new NotImplementedException();
        }

        public async Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            var apiKey = _configuration["SendGrid:ApiKey"];
            var client = new SendGridClient(apiKey);
            var from = new EmailAddress(
                _configuration["SendGrid:From"],
                _configuration["SendGrid:FromName"] ?? string.Empty);
            var to = new EmailAddress(email);
            var msg = MailHelper.CreateSingleEmail(from, to, subject, "", htmlMessage);
            var response = await client.SendEmailAsync(msg);
            // Optional: Check response and login
        }

        public Task SendEmailWithTemplateAsync(string email, string subject, EmailData emailData)
        {
            throw new NotImplementedException();
        }
    }
}
