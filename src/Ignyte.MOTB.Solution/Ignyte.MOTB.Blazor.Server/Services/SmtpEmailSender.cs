using System.Configuration;
using System.Net;
using System.Net.Mail;
using System.Resources;

using Ignyte.MOTB.Blazor.Client.Services;
using Ignyte.MOTB.RazorComponents.SharedClasses;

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
        /// <param name="emailData"></param>
        /// <returns></returns>
        public async Task SendJoinGroupEmailWithTemplateAsync(string email, string subject, EmailData emailData)
        {
            var smtpClient = new SmtpClient(_configuration["Smtp:Server"])
            {
                Port = int.Parse(_configuration["Smtp:Port"] ?? string.Empty),
                Credentials = new NetworkCredential(_configuration["Smtp:UserName"], _configuration["Smtp:Password"]),
                EnableSsl = Convert.ToBoolean(_configuration["Smtp:UseSsl"]),
            };

            emailData.FromName = _configuration["Smtp:FromName"] ?? string.Empty;
            emailData.PoweredByHref = _configuration["PoweredBy:Href"] ?? string.Empty;
            emailData.PoweredByName = _configuration["PoweredBy:Name"] ?? string.Empty;
            emailData.EnvironmentTitle = _configuration["EnvironmentTitle"] ?? string.Empty;
            var environmentTitle = _configuration["EnvironmentTitle"] ?? string.Empty;

            var mailMessage = new MailMessage
            {
                From = new MailAddress(
                    _configuration["Smtp:FromAddress"] ?? string.Empty,
                    _configuration["Smtp:FromName"] ?? string.Empty),
                Subject = subject.Replace("ENVIRONMENT_TITLE", environmentTitle),
                Body = GetMailBodyFromTemplate(emailData, Properties.Resources.JoinGroupEmail),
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

            var environmentTitle = _configuration["EnvironmentTitle"] ?? string.Empty;

            var mailMessage = new MailMessage
            {
                From = new MailAddress(
                    _configuration["Smtp:FromAddress"] ?? string.Empty,
                    _configuration["Smtp:FromName"] ?? string.Empty),
                Subject = subject.Replace("ENVIRONMENT_TITLE", environmentTitle),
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

            ResourceManager rm = new ResourceManager("Ignyte.MOTB.Blazor.Server.Properties.Resources", typeof(SmtpEmailSender).Assembly);
            var emailTemplate = rm.GetString("ConfirmationEmail") ?? string.Empty;

            emailData.FromName = _configuration["Smtp:FromName"] ?? string.Empty;
            emailData.PoweredByHref = _configuration["PoweredBy:Href"] ?? string.Empty;
            emailData.PoweredByName = _configuration["PoweredBy:Name"] ?? string.Empty;
            emailData.EnvironmentTitle = _configuration["EnvironmentTitle"] ?? string.Empty;
            var environmentTitle = _configuration["EnvironmentTitle"] ?? string.Empty;

            var mailMessage = new MailMessage
            {
                From = new MailAddress(
                    _configuration["Smtp:FromAddress"] ?? string.Empty,
                    _configuration["Smtp:FromName"] ?? string.Empty),
                Subject = subject.Replace("ENVIRONMENT_TITLE", environmentTitle),
                Body = GetMailBodyFromTemplate(emailData, emailTemplate),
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

            ResourceManager rm = new ResourceManager("Ignyte.MOTB.Blazor.Server.Properties.Resources", typeof(SmtpEmailSender).Assembly);
            var emailTemplate = rm.GetString("ResetPasswordEmail") ?? string.Empty;

            emailData.FromName = _configuration["Smtp:FromName"] ?? string.Empty;
            emailData.PoweredByHref = _configuration["PoweredBy:Href"] ?? string.Empty;
            emailData.PoweredByName = _configuration["PoweredBy:Name"] ?? string.Empty;
            emailData.EnvironmentTitle = _configuration["EnvironmentTitle"] ?? string.Empty;
            var environmentTitle = _configuration["EnvironmentTitle"] ?? string.Empty;

            var mailMessage = new MailMessage
            {
                From = new MailAddress(
                    _configuration["Smtp:FromAddress"] ?? string.Empty,
                    _configuration["Smtp:FromName"] ?? string.Empty),
                Subject = subject.Replace("ENVIRONMENT_TITLE", environmentTitle),
                Body = GetMailBodyFromTemplate(emailData, emailTemplate),
                IsBodyHtml = true,
            };
            mailMessage.To.Add(email);
            await smtpClient.SendMailAsync(mailMessage);
        }


        /// <summary>
        /// Sends email for account creation with group join notification
        /// </summary>
        /// <param name="email"></param>
        /// <param name="subject"></param>
        /// <param name="emailData"></param>
        /// <returns></returns>
        public async Task SendAccountAndGroupJoinEmailAsync(string email, string subject, EmailData emailData)
        {
            var smtpClient = new SmtpClient(_configuration["Smtp:Server"])
            {
                Port = int.Parse(_configuration["Smtp:Port"] ?? string.Empty),
                Credentials = new NetworkCredential(_configuration["Smtp:UserName"], _configuration["Smtp:Password"]),
                EnableSsl = Convert.ToBoolean(_configuration["Smtp:UseSsl"]),
            };

            ResourceManager rm = new ResourceManager("Ignyte.MOTB.Blazor.Server.Properties.Resources", typeof(SmtpEmailSender).Assembly);
            var emailTemplate = rm.GetString("AccountAndGroupJoinEmail") ?? string.Empty;

            emailData.FromName = _configuration["Smtp:FromName"] ?? string.Empty;
            emailData.PoweredByHref = _configuration["PoweredBy:Href"] ?? string.Empty;
            emailData.PoweredByName = _configuration["PoweredBy:Name"] ?? string.Empty;
            emailData.EnvironmentTitle = _configuration["EnvironmentTitle"] ?? string.Empty;
            var environmentTitle = _configuration["EnvironmentTitle"] ?? string.Empty;

            var mailMessage = new MailMessage
            {
                From = new MailAddress(
                    _configuration["Smtp:FromAddress"] ?? string.Empty,
                    _configuration["Smtp:FromName"] ?? string.Empty),
                Subject = subject.Replace("ENVIRONMENT_TITLE", environmentTitle),
                Body = GetMailBodyFromTemplate(emailData, emailTemplate),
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
        public string GetMailBodyFromTemplate(EmailData emailData, string emailTemplate)
        {
            var returnBody = emailTemplate
                .Replace("%RETURN_URL%", emailData.ReturnURL)
                .Replace("%ICON_URL%", emailData.IconURL)
                .Replace("%INVITING_EMAIL%", emailData.InvitingEmail)
                .Replace("%GROUP_NAME_TO_JOIN%", emailData.GroupName)
                .Replace("%FROM_NAME%", emailData.FromName)
                .Replace("%POWERED_BY_HREF%", emailData.PoweredByHref)
                .Replace("%POWERED_BY_NAME%", emailData.PoweredByName)
                .Replace("%ENVIRONMENT_TITLE%", emailData.EnvironmentTitle);

            return returnBody;
        }
    }
}
