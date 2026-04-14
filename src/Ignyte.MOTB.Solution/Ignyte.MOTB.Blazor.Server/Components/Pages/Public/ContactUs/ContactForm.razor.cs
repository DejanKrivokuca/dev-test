using Ignyte.MOTB.Blazor.Server.Services.ContactUs;
using Ignyte.MOTB.RazorComponents.SharedClasses;
using Microsoft.AspNetCore.Components;

namespace Ignyte.MOTB.Blazor.Server.Components.Pages.Public.ContactUs
{
    public partial class ContactForm : ComponentBase
    {
        [Parameter] public CustomComponentBase.MOTBEnvironment Environment { get; set; } = CustomComponentBase.MOTBEnvironment.Motb;
        private ContactModel ContactModelData { get; set; } = new();
        private bool _isSubmitting = false;
        private string _submitMessage = string.Empty;
        private bool _isSuccess = false;
        private bool _captchaVerified = false;
        private SlidePuzzleCaptcha? _captcha;

        private async Task HandleSubmit()
        {
            _isSubmitting = true;
            _submitMessage = string.Empty;
            StateHasChanged();
            await Task.Yield(); // prikaži "SENDING..." odmah

            try
            {
                // Honeypot — silently "succeed" so bots don't learn the trap
                if (!string.IsNullOrEmpty(ContactModelData.Website))
                {
                    Logger.LogWarning("Contact form spam blocked by honeypot");
                    _isSuccess = true;
                    _submitMessage = Localizer["Contact_Form_SuccessMessage"];
                    ContactModelData = new ContactModel();
                    if (_captcha is not null)
                        await _captcha.ResetAsync();
                    return;
                }

                // Captcha gate
                if (!_captchaVerified)
                {
                    _isSuccess = false;
                    _submitMessage = Localizer["Contact_Form_CaptchaRequired"];
                    return;
                }

                var result = await EmailService.SendContactFormEmailAsync(ContactModelData);

                if (result.Success)
                {
                    _isSuccess = true;
                    _submitMessage = Localizer["Contact_Form_SuccessMessage"];
                    ContactModelData = new ContactModel(); // reset forme
                    if (_captcha is not null)
                        await _captcha.ResetAsync();
                }
                else
                {
                    _isSuccess = false;
                    _submitMessage = result.ErrorMessage ?? "Failed to send message. Please try again.";
                }
            }
            catch (Exception ex)
            {
                _isSuccess = false;
                _submitMessage = "An unexpected error occurred. Please try again later.";
                Logger.LogError("Contact form error: {ExceptionObject}", ex.Message);
            }
            finally
            {
                _isSubmitting = false;
                StateHasChanged();
            }
        }
    }
}
