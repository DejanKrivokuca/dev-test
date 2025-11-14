using System.Net;
using System.Net.Mail;

namespace Ignyte.MOTB.Blazor.Server.Services.ContactUs
{
    public class ContactUsService : IContactUsService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<ContactUsService> _logger;

        public ContactUsService(IConfiguration configuration, ILogger<ContactUsService> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }


        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string GetContactEmail()
        {
            var returnEmail = "";
            
            var toEmail = _configuration["Smtp:ToEmail"];

            if (string.IsNullOrEmpty(toEmail))
            {
                var error = "Recipient email is not configured";
                _logger.LogError(error);

            }
            else
            {
                returnEmail = toEmail;
            }

            return returnEmail;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="contactModelData"></param>
        /// <returns></returns>
        public async Task<EmailResult> SendContactFormEmailAsync(ContactModel contactModelData)
        {
            try
            {
                var contactData = new ContactFormData
                {
                    Name = contactModelData.Name,
                    Email = contactModelData.Email,
                    Phone = contactModelData.Phone,
                    Organization = contactModelData.Organization,
                    Address = contactModelData.Address,
                    City = contactModelData.City,
                    State = contactModelData.State,
                    Zip = contactModelData.Zip,
                    Message = contactModelData.Message
                };

                var toEmail = _configuration["Smtp:ToEmail"];

                if (string.IsNullOrEmpty(toEmail))
                {
                    var error = "Recipient email is not configured";
                    _logger.LogError(error);
                    return EmailResult.CreateFailure(error);
                }

                var subject = $"New Contact Form Submission from {contactData.Name}";
                var body = CreateContactFormEmailBody(contactData);

                return await SendEmailAsync(toEmail, subject, body, contactData.Email);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in SendContactFormEmailAsync");
                return EmailResult.CreateFailure("Failed to process contact form submission");
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public List<StateOption> GetStates()
        {
            List<StateOption> returnStateList =
            [
                new() { Text = "Alabama", Value = "AL" },
                new() { Text = "Alaska", Value = "AK" },
                new() { Text = "Arizona", Value = "AZ" },
                new() { Text = "Arkansas", Value = "AR" },
                new() { Text = "California", Value = "CA" },
                new() { Text = "Colorado", Value = "CO" },
                new() { Text = "Connecticut", Value = "CT" },
                new() { Text = "Delaware", Value = "DE" },
                new() { Text = "Florida", Value = "FL" },
                new() { Text = "Georgia", Value = "GA" },
                new() { Text = "Hawaii", Value = "HI" },
                new() { Text = "Idaho", Value = "ID" },
                new() { Text = "Illinois", Value = "IL" },
                new() { Text = "Indiana", Value = "IN" },
                new() { Text = "Iowa", Value = "IA" },
                new() { Text = "Kansas", Value = "KS" },
                new() { Text = "Kentucky", Value = "KY" },
                new() { Text = "Louisiana", Value = "LA" },
                new() { Text = "Maine", Value = "ME" },
                new() { Text = "Maryland", Value = "MD" },
                new() { Text = "Massachusetts", Value = "MA" },
                new() { Text = "Michigan", Value = "MI" },
                new() { Text = "Minnesota", Value = "MN" },
                new() { Text = "Mississippi", Value = "MS" },
                new() { Text = "Missouri", Value = "MO" },
                new() { Text = "Montana", Value = "MT" },
                new() { Text = "Nebraska", Value = "NE" },
                new() { Text = "Nevada", Value = "NV" },
                new() { Text = "New Hampshire", Value = "NH" },
                new() { Text = "New Jersey", Value = "NJ" },
                new() { Text = "New Mexico", Value = "NM" },
                new() { Text = "New York", Value = "NY" },
                new() { Text = "North Carolina", Value = "NC" },
                new() { Text = "North Dakota", Value = "ND" },
                new() { Text = "Ohio", Value = "OH" },
                new() { Text = "Oklahoma", Value = "OK" },
                new() { Text = "Oregon", Value = "OR" },
                new() { Text = "Pennsylvania", Value = "PA" },
                new() { Text = "Rhode Island", Value = "RI" },
                new() { Text = "South Carolina", Value = "SC" },
                new() { Text = "South Dakota", Value = "SD" },
                new() { Text = "Tennessee", Value = "TN" },
                new() { Text = "Texas", Value = "TX" },
                new() { Text = "Utah", Value = "UT" },
                new() { Text = "Vermont", Value = "VT" },
                new() { Text = "Virginia", Value = "VA" },
                new() { Text = "Washington", Value = "WA" },
                new() { Text = "West Virginia", Value = "WV" },
                new() { Text = "Wisconsin", Value = "WI" },
                new() { Text = "Wyoming", Value = "WY" }
            ];
            return returnStateList;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="to"></param>
        /// <param name="subject"></param>
        /// <param name="body"></param>
        /// <param name="replyTo"></param>
        /// <returns></returns>
        public async Task<EmailResult> SendEmailAsync(string to, string subject, string body, string? replyTo = null)
        {
            try
            {
                // Validate email configuration
                var validationResult = ValidateEmailConfiguration();
                if (!validationResult.Success)
                {
                    return validationResult;
                }

                var smtpHost = _configuration["Smtp:Server"]!;
                var smtpPort = int.Parse(_configuration["Smtp:Port"] ?? "587");
                var smtpUsername = _configuration["Smtp:UserName"]!;
                var smtpPassword = _configuration["Smtp:Password"]!;
                var fromEmail = _configuration["Smtp:FromAddress"] ?? smtpUsername;
                var fromName = _configuration["Smtp:FromName"] ?? "Contact Form";

                var mailMessage = new MailMessage
                {
                    From = new MailAddress(fromEmail, fromName),
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = true
                };

                mailMessage.To.Add(to);

                if (!string.IsNullOrEmpty(replyTo))
                {
                    mailMessage.ReplyToList.Add(new MailAddress(replyTo));
                }

                using var smtpClient = new SmtpClient(smtpHost, smtpPort)
                {
                    EnableSsl = true,
                    Credentials = new NetworkCredential(smtpUsername, smtpPassword),
                    Timeout = 30000 // 30 seconds timeout
                };

                await smtpClient.SendMailAsync(mailMessage);

                _logger.LogInformation("Email sent successfully to {To} with subject: {Subject}", to, subject);
                return EmailResult.CreateSuccess();
            }
            catch (SmtpException ex)
            {
                _logger.LogError(ex, "SMTP error while sending email to {To}", to);
                return EmailResult.CreateFailure("Email server error. Please try again later.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error while sending email to {To}", to);
                return EmailResult.CreateFailure("Failed to send email. Please try again later.");
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private EmailResult ValidateEmailConfiguration()
        {
            var requiredSettings = new[]
            {
                ("Smtp:Server", _configuration["Smtp:Server"]),
                ("Smtp:UserName", _configuration["Smtp:UserName"]),
                ("Smtp:Password", _configuration["Smtp:Password"]),
                ("Smtp:ToEmail", _configuration["Smtp:ToEmail"])
            };

            foreach (var (key, value) in requiredSettings)
            {
                if (string.IsNullOrEmpty(value))
                {
                    var error = $"Email configuration '{key}' is missing";
                    _logger.LogError(error);
                    return EmailResult.CreateFailure("Email service is not properly configured");
                }
            }

            return EmailResult.CreateSuccess();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="contactData"></param>
        /// <returns></returns>
        private string CreateContactFormEmailBody(ContactFormData contactData)
        {
            return $@"
            <html>
            <body style='font-family: Arial, sans-serif; line-height: 1.6; color: #333;'>
                <div style='max-width: 600px; margin: 0 auto; padding: 20px;'>
                    <div style='background-color: #ff6600; color: white; padding: 20px; text-align: center;'>
                        <h1 style='margin: 0; font-size: 24px;'>New Contact Form Submission</h1>
                    </div>
                    
                    <div style='background-color: #f9f9f9; padding: 20px; border: 1px solid #ddd;'>
                        <h2 style='color: #ff6600; margin-top: 0;'>Contact Information</h2>
                        
                        <table style='width: 100%; border-collapse: collapse;'>
                            <tr>
                                <td style='padding: 8px 12px; font-weight: bold; background-color: #fff; border: 1px solid #ddd; width: 30%;'>Name:</td>
                                <td style='padding: 8px 12px; background-color: #fff; border: 1px solid #ddd;'>{System.Web.HttpUtility.HtmlEncode(contactData.Name)}</td>
                            </tr>
                            <tr>
                                <td style='padding: 8px 12px; font-weight: bold; background-color: #f8f8f8; border: 1px solid #ddd;'>Email:</td>
                                <td style='padding: 8px 12px; background-color: #f8f8f8; border: 1px solid #ddd;'>
                                    <a href='mailto:{System.Web.HttpUtility.HtmlEncode(contactData.Email)}' style='color: #ff6600;'>{System.Web.HttpUtility.HtmlEncode(contactData.Email)}</a>
                                </td>
                            </tr>
                            <tr>
                                <td style='padding: 8px 12px; font-weight: bold; background-color: #fff; border: 1px solid #ddd;'>Phone:</td>
                                <td style='padding: 8px 12px; background-color: #fff; border: 1px solid #ddd;'>{System.Web.HttpUtility.HtmlEncode(contactData.Phone)}</td>
                            </tr>
                            <tr>
                                <td style='padding: 8px 12px; font-weight: bold; background-color: #f8f8f8; border: 1px solid #ddd;'>Organization:</td>
                                <td style='padding: 8px 12px; background-color: #f8f8f8; border: 1px solid #ddd;'>{System.Web.HttpUtility.HtmlEncode(contactData.Organization)}</td>
                            </tr>
                            <tr>
                                <td style='padding: 8px 12px; font-weight: bold; background-color: #fff; border: 1px solid #ddd;'>Address:</td>
                                <td style='padding: 8px 12px; background-color: #fff; border: 1px solid #ddd;'>{System.Web.HttpUtility.HtmlEncode(contactData.Address)}</td>
                            </tr>
                            <tr>
                                <td style='padding: 8px 12px; font-weight: bold; background-color: #f8f8f8; border: 1px solid #ddd;'>City:</td>
                                <td style='padding: 8px 12px; background-color: #f8f8f8; border: 1px solid #ddd;'>{System.Web.HttpUtility.HtmlEncode(contactData.City)}</td>
                            </tr>
                            <tr>
                                <td style='padding: 8px 12px; font-weight: bold; background-color: #fff; border: 1px solid #ddd;'>State:</td>
                                <td style='padding: 8px 12px; background-color: #fff; border: 1px solid #ddd;'>{System.Web.HttpUtility.HtmlEncode(contactData.State)}</td>
                            </tr>
                            <tr>
                                <td style='padding: 8px 12px; font-weight: bold; background-color: #f8f8f8; border: 1px solid #ddd;'>Zip:</td>
                                <td style='padding: 8px 12px; background-color: #f8f8f8; border: 1px solid #ddd;'>{System.Web.HttpUtility.HtmlEncode(contactData.Zip)}</td>
                            </tr>
                        </table>
                        
                        <h2 style='color: #ff6600; margin-top: 30px;'>Message:</h2>
                        <div style='background-color: #fff; padding: 20px; border: 1px solid #ddd; border-left: 4px solid #ff6600;'>
                            {System.Web.HttpUtility.HtmlEncode(contactData.Message).Replace("\n", "<br>")}
                        </div>
                        
                        <div style='margin-top: 30px; padding: 15px; background-color: #e9ecef; border-radius: 5px;'>
                            <p style='margin: 0; color: #666; font-size: 12px;'>
                                <strong>Submission Details:</strong><br>
                                Received: {DateTime.Now:yyyy-MM-dd HH:mm:ss} UTC<br>
                                Source: Website Contact Form
                            </p>
                        </div>
                    </div>
                    
                    <div style='text-align: center; padding: 20px; color: #666; font-size: 12px;'>
                        <p>This email was automatically generated from your website contact form.</p>
                    </div>
                </div>
            </body>
            </html>";
        }
    }
}