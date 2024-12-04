using System.Configuration;
using System.Net;
using System.Net.Mail;
using Ignyte.MOTB.Blazor.Server.EmailTemplates;

namespace Ignyte.MOTB.Blazor.Server.Services
{
    public class SmtpEmailSender : IEmailSender
    {
        private readonly IConfiguration _configuration;

        public SmtpEmailSender(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="email"></param>
        /// <param name="subject"></param>
        /// <param name="htmlMessage"></param>
        /// <returns></returns>
        public async Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            var smtpClient = new SmtpClient(_configuration["Smtp:Server"])
            {
                Port = int.Parse(_configuration["Smtp:Port"] ?? string.Empty),
                Credentials = new NetworkCredential(_configuration["Smtp:UserName"], _configuration["Smtp:Password"]),
                EnableSsl = Convert.ToBoolean(_configuration["Smtp:UseSsl"]),
            };

            var mailMessage = new MailMessage
            {
                From = new MailAddress(_configuration["Smtp:FromAddress"] ?? string.Empty),
                Subject = subject,
                Body = htmlMessage,
                IsBodyHtml = true,
            };
            mailMessage.To.Add(email);

            await smtpClient.SendMailAsync(mailMessage);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="email"></param>
        /// <param name="subject"></param>
        /// <param name="emailData"></param>
        /// <returns></returns>
        public async Task SendEmailWithTemplateAsync(string email, string subject, EmailData emailData)
        {
            var smtpClient = new SmtpClient(_configuration["Smtp:Server"])
            {
                Port = int.Parse(_configuration["Smtp:Port"] ?? string.Empty),
                Credentials = new NetworkCredential(_configuration["Smtp:UserName"], _configuration["Smtp:Password"]),
                EnableSsl = Convert.ToBoolean(_configuration["Smtp:UseSsl"]),
            };

            var mailMessage = new MailMessage
            {
                From = new MailAddress(_configuration["Smtp:FromAddress"] ?? string.Empty),
                Subject = subject,
                Body = await GetMailBodyFromTemplate(emailData, "EmailTemplates/ConfirmationEmail.html"),
                IsBodyHtml = true,
            };
            mailMessage.To.Add(email);

            await smtpClient.SendMailAsync(mailMessage);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="email"></param>
        /// <param name="subject"></param>
        /// <param name="emailData"></param>
        /// <returns></returns>
        public async Task SendResetEmailWithTemplateAsync(string email, string subject, EmailData emailData)
        {
            var smtpClient = new SmtpClient(_configuration["Smtp:Server"])
            {
                Port = int.Parse(_configuration["Smtp:Port"] ?? string.Empty),
                Credentials = new NetworkCredential(_configuration["Smtp:UserName"], _configuration["Smtp:Password"]),
                EnableSsl = Convert.ToBoolean(_configuration["Smtp:UseSsl"]),
            };

            var mailMessage = new MailMessage
            {
                From = new MailAddress(_configuration["Smtp:FromAddress"] ?? string.Empty),
                Subject = subject,
                Body = await GetMailBodyFromTemplate(emailData, "EmailTemplates/ResetPasswordEmail.html"),
                IsBodyHtml = true,
            };
            mailMessage.To.Add(email);
            await smtpClient.SendMailAsync(mailMessage);
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="emailData"></param>
        /// <param name="emailTemplate"></param>
        /// <returns></returns>
        public async Task<string> GetMailBodyFromTemplate(EmailData emailData, string emailTemplate)
        {
            var template = await File.ReadAllTextAsync(emailTemplate);

            var returnBody = template
                .Replace("%RETURN_URL%", emailData.ReturnURL)
                .Replace("%ICON_URL%", emailData.IconURL);

            return returnBody;
        }
    }
}
